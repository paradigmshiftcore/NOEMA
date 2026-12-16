using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using NOEMA.Combat;
using NOEMA.Dive;
using NOEMA.Presentation;

namespace NOEMA.Tests
{
    internal class DemoTests
    {
        static Battle Arena(params Mod[] mods)=>new Battle(42,5000,200,0,1000,1000,new HashSet<Mod>(mods));

        [Test] public void PresenterSnapshotsAndCommandsAreIndependent()
        {
            var b=Arena();
            var commands=new List<string>();
            var presenter=new BattlePresenter(commands.Add);
            var snapshot=presenter.Read(b);
            presenter.Swap();
            presenter.EndTurn();
            CollectionAssert.AreEqual(new[]{"swap","end"},commands);
            Assert.AreEqual(0,b.Active);
            Assert.AreEqual(1,snapshot.Turn);
            Assert.True(b.Swap());
            Assert.AreEqual(0,snapshot.Active);
            Assert.AreEqual(1,presenter.Read(b).Active);
        }

        [Test] public void ArtAndLayoutProfilesPreserveDefaultGeometry()
        {
            var layout=UnityEngine.ScriptableObject.CreateInstance<UiLayoutProfile>();
            var background=UnityEngine.ScriptableObject.CreateInstance<BackgroundArtProfile>();
            try
            {
                Assert.AreEqual(new UnityEngine.Rect(8,8,56,56),layout.pauseButton);
                Assert.AreEqual(35,background.height);
                Assert.IsNull(new ArtProvider().Override<UnityEngine.Texture2D>("missing"));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(layout);
                UnityEngine.Object.DestroyImmediate(background);
            }
        }

        [Test] public void CombatTraceHasDeterministicParentsAndRejectsInvalidCommands()
        {
            var a=Arena(Mod.Boost,Mod.Echo);
            var b=Arena(Mod.Boost,Mod.Echo);
            foreach(var battle in new[]{a,b})
            {
                Assert.True(battle.Play(0));
                Assert.True(battle.Play(1));
                Assert.AreEqual(7,battle.Trace.Count(e=>e.Kind=="blade-hit"));
                Assert.AreEqual(2,battle.Trace.Count(e=>e.Source=="mod:echo"));
                Assert.False(battle.TraceTruncated);
                foreach(var e in battle.Trace.Where(e=>e.Parent!=0))
                {
                    var parent=battle.Trace.Single(p=>p.Id==e.Parent);
                    Assert.Less(parent.Id,e.Id);
                    Assert.AreEqual(parent.Depth+1,e.Depth);
                }
                long last=battle.Trace.Last().Id;
                Assert.False(battle.Play(1));
                Assert.AreEqual(last,battle.Trace.Last().Id);
            }
            CollectionAssert.AreEqual(a.Trace.Select(e=>$"{e.Id}/{e.Parent}/{e.Kind}/{e.Source}/{e.Amount}"),
                b.Trace.Select(e=>$"{e.Id}/{e.Parent}/{e.Kind}/{e.Source}/{e.Amount}"));
        }

        [Test] public void CombatTraceBudgetDoesNotChangeDamage()
        {
            var b=Arena();
            Assert.True(b.Play(0));
            b.Front.Resource=200; // synthetic stress fixture, beyond normal capacity
            Assert.True(b.Play(1));
            Assert.True(b.TraceTruncated);
            Assert.AreEqual(Battle.TraceBudget,b.Trace.Count);
            Assert.AreEqual(0,b.Enemy);
        }

        [Test] public void EffectBudgetRejectsExcessDepthAndCount()
        {
            var budget=new EffectBudget(2,1);
            int count=0;
            Assert.True(budget.TryExecute(0,()=>{
                count++;
                Assert.False(budget.TryExecute(2,()=>count++));
                Assert.True(budget.TryExecute(1,()=>count++));
            }));
            Assert.False(budget.TryExecute(0,()=>count++));
            Assert.AreEqual(2,count);
        }

        [Test] public void HistoryEvictsWholeCommands()
        {
            var b=Arena();
            Assert.True(b.Play(0));
            for(int i=0;i<Battle.HistoryCommands+2;i++) Assert.True(b.Swap());
            Assert.True(b.HistoryTruncated);
            Assert.AreEqual(Battle.HistoryCommands,b.History.Count());
            foreach(var group in b.History)
            {
                Assert.AreEqual(0,group[0].Parent);
                Assert.True(group.All(e=>e.Parent==0 || group.Any(p=>p.Id==e.Parent)));
            }
        }

        [Test] public void CompiledModSourceBelongsToInstanceNotCopy()
        {
            var chips=new List<Chip>{
                new Chip(Mod.Echo){Owner=0,Stored=true,Equipped=true,Target=1,Serial=9,Key="echo-test"},
                new Chip(Mod.Copy){Owner=0,Stored=true,Equipped=true,Target=1,Serial=10}
            };
            var loadout=new Loadout(0,chips);
            var deck=loadout.Deck();
            Assert.AreEqual("mod:echo:AI-07:echo-test",deck.Single(c=>c.Id==1).ModSource(Mod.Echo));
            Assert.AreEqual(0,deck.Single(c=>c.Id==110).Repeat);
            Assert.IsEmpty(deck.Single(c=>c.Id==110).ModSources);
        }

        [Test] public void TurnTraceRecordsBothDecksAndImpact()
        {
            var b=Arena();
            Assert.True(b.Swap());
            Assert.True(b.Play(0));
            Assert.True(b.End());
            Assert.AreEqual(150,b.Trace.Single(e=>e.Source=="protocol:impact").Amount);
            var start=b.Trace.Single(e=>e.Kind=="turn-start");
            Assert.AreEqual(2,start.Turn);
            Assert.AreEqual(10,b.Trace.Count(e=>e.Kind=="draw"));
            Assert.AreEqual(9,b.Trace.Count(e=>e.Kind=="discard"));
            Assert.True(b.Trace.Where(e=>e.Kind=="draw").All(e=>e.Parent==start.Id));
            Assert.AreEqual(4,b.Energy);
        }

        [Test] public void TerminalTraceDoesNotStartAnotherTurn()
        {
            var b=new Battle(42,100,200,0,1000,1000,new HashSet<Mod>());
            Assert.True(b.Play(0));
            Assert.True(b.Play(1));
            Assert.True(b.Trace.Any(e=>e.Kind=="victory"));
            Assert.False(b.End());
            var defeat=new Battle(42,5000,200,0,1,1,new HashSet<Mod>());
            Assert.True(defeat.End());
            Assert.True(defeat.Trace.Any(e=>e.Kind=="forced-swap"));
            Assert.True(defeat.End());
            Assert.True(defeat.Trace.Any(e=>e.Kind=="defeat"));
            Assert.False(defeat.Trace.Any(e=>e.Kind=="turn-start"));
        }

        [Test] public void SettlementTraceIsCappedAndIdempotent()
        {
            var b=new Battle(42,100,200,0,980,1000,new HashSet<Mod>());
            Assert.True(b.Play(0));
            Assert.True(b.Play(1));
            b.TraceSettlement(new[]{1000,1000},new[]{"mod:regen:test",""});
            var repair=b.Trace.Single(e=>e.Kind=="post-battle-repair");
            Assert.AreEqual(20,repair.Amount);
            Assert.AreEqual("mod:regen:test",repair.Source);
            Assert.AreEqual(980,b.Team[0].Hp);
            b.TraceSettlement(new[]{1000,1000},new[]{"mod:regen:test",""});
            Assert.AreEqual(repair.Id,b.Trace.Last().Id);
            Assert.True(b.History.SelectMany(g=>g).Any(e=>e.Kind=="victory"));
        }

        [Test] public void DispatcherRejectsCyclesAndSharesBudget()
        {
            var d=new EffectDispatcher(2,2);
            var order=new List<string>();
            Assert.False(d.Dispatch("off",()=>false,null,()=>Assert.Fail(),null));
            Assert.False(d.Dispatch("blocked",null,()=>false,()=>Assert.Fail(),null));
            Assert.True(d.Dispatch("a",()=>true,()=>true,()=>{
                order.Add("a");
                Assert.False(d.Dispatch("a",null,null,()=>Assert.Fail(),null));
                Assert.True(d.Dispatch("b",null,null,()=>{
                    order.Add("b");
                    Assert.False(d.Dispatch("a",null,null,()=>Assert.Fail(),null));
                },()=>order.Add("feedback-b")));
            },()=>order.Add("feedback-a")));
            Assert.False(d.Dispatch("c",null,null,()=>Assert.Fail(),null));
            CollectionAssert.AreEqual(new[]{"a","b","feedback-b","feedback-a"},order);
        }

        [Test] public void DispatcherDepthIsDerivedFromNestedCalls()
        {
            var d=new EffectDispatcher(10,0);
            Assert.True(d.Dispatch("root",null,null,()=>{
                Assert.False(d.Dispatch("child",null,null,()=>Assert.Fail(),null));
            },null));
            Assert.True(d.Dispatch("next",null,null,()=>{},null));
        }

        [Test] public void DispatcherGuardsPredicateAndFeedbackReentry()
        {
            var d=new EffectDispatcher(4,2);
            int effects=0;
            Assert.True(d.Dispatch("a",()=>{
                Assert.False(d.Dispatch("a",null,null,()=>Assert.Fail(),null));
                return true;
            },()=>{
                Assert.False(d.Dispatch("a",null,null,()=>Assert.Fail(),null));
                return true;
            },()=>effects++,()=>{
                Assert.False(d.Dispatch("a",null,null,()=>Assert.Fail(),null));
            }));
            Assert.AreEqual(1,effects);
        }

        [Test] public void DispatcherBoundsCrossSourcePredicateDepth()
        {
            var d=new EffectDispatcher(4,0);
            Assert.True(d.Dispatch("root",()=>{
                Assert.False(d.Dispatch("trigger-child",()=>{ Assert.Fail(); return true; },null,()=>{},null));
                return true;
            },()=>{
                Assert.False(d.Dispatch("condition-child",null,()=>{ Assert.Fail(); return true; },()=>{},null));
                return true;
            },()=>{},null));
            Assert.True(d.Dispatch("next",null,null,()=>{},null));
        }

        [Test] public void SharedRefundPolicyCapsWhAndResetsWithoutChangingLegacyDefault()
        {
            foreach(bool shared in new[]{false,true})
            {
                var b=new Battle(42,5000,200,0,1000,1000,new HashSet<Mod>(),sharedRefund:shared);
                var p=b.Front;
                p.Hand.Clear();
                p.Resource=12;
                for(int i=0;i<3;i++)
                {
                    var card=new Card(100+i,5,false,false,false,true);
                    card.Refund=2;
                    p.Hand.Add(card);
                    Assert.True(b.Play(card.Id));
                }
                Assert.AreEqual(shared?6:8,b.Energy);
                Assert.AreEqual(shared?2:0,b.SharedRefundWh);
                Assert.True(b.End());
                Assert.AreEqual(0,b.SharedRefundWh);
                Assert.AreEqual(4,b.Energy);
            }
        }

        [Test] public void RewardGatesRequireRegionDepthAndCompatibility()
        {
            var rules=new[]{new RewardRule(Mod.Boost,"*",0),new RewardRule(Mod.Echo,"ECHO",3),
                new RewardRule(Mod.Copy,"NULL",2),new RewardRule(Mod.Power,"ECHO",3)};
            var compatible=new[]{Mod.Boost,Mod.Echo,Mod.Copy};
            CollectionAssert.AreEqual(new[]{Mod.Boost},RewardService.Eligible(rules,"ECHO",2,compatible));
            CollectionAssert.AreEqual(new[]{Mod.Boost,Mod.Echo},RewardService.Eligible(rules,"ECHO",3,compatible));
            CollectionAssert.AreEqual(new[]{Mod.Boost,Mod.Copy},RewardService.Eligible(rules,"NULL",3,compatible));
            Assert.Throws<InvalidOperationException>(()=>RewardService.Generate(42,true,
                RewardService.Eligible(rules,"ECHO",3,compatible),new Mod[0]));
        }

        [Test] public void RewardServicePreservesLegacyRandomSequence()
        {
            var all=Enum.GetValues(typeof(Mod)).Cast<Mod>().ToArray();
            foreach(bool modern in new[]{false,true})
            foreach(uint seed in new uint[]{0,42,7919,uint.MaxValue})
            foreach(var owned in new[]{new[]{Mod.Boost},all})
            {
                var pool=all.Where(m=>!owned.Contains(m)).ToList();
                if(pool.Count<3) pool=all.ToList();
                var rng=new NOEMA.Core.SeedStream(seed);
                var expected=new List<string>();
                while(expected.Count<3)
                {
                    var m=pool[rng.Next(pool.Count)];
                    int roll=modern && m!=Mod.Copy && m!=Mod.Trim?rng.Next(3):0;
                    expected.Add(m+"/"+roll);
                    pool.Remove(m);
                }
                CollectionAssert.AreEqual(expected,RewardService.Generate(seed,modern,all,owned).Select(c=>c.Type+"/"+c.Roll));
            }
        }

        [Test] public void GatedRewardPreviewNeverFallsBackToLockedTypes()
        {
            var rules=new[]{new RewardRule(Mod.Boost,"*",0),new RewardRule(Mod.Cool,"*",0),
                new RewardRule(Mod.Power,"*",0),new RewardRule(Mod.Echo,"ECHO",4)};
            var all=Enum.GetValues(typeof(Mod)).Cast<Mod>().ToArray();
            var owned=new[]{Mod.Boost,Mod.Cool,Mod.Power};
            for(uint seed=0;seed<32;seed++)
            {
                var result=RewardService.GenerateGated(seed,true,rules,"ECHO",3,all,owned);
                CollectionAssert.AreEquivalent(owned,result.Select(c=>c.Type));
            }
            Assert.Throws<InvalidOperationException>(()=>RewardService.GenerateGated(42,true,rules,"NULL",0,
                new[]{Mod.Boost,Mod.Cool},owned));
            Assert.IsNotEmpty(RewardService.Validate(rules.Concat(new[]{rules[0]}),"NULL",0,all));
        }

        [Test] public void GatedRewardPreviewIsDeterministicAndRejectsInvalidRules()
        {
            var all=Enum.GetValues(typeof(Mod)).Cast<Mod>().ToArray();
            var rules=all.Select(m=>new RewardRule(m,"NULL",2)).ToArray();
            var a=RewardService.GenerateGated(42,true,rules,"NULL",2,all,new Mod[0]);
            var b=RewardService.GenerateGated(42,true,rules,"NULL",2,all,new Mod[0]);
            CollectionAssert.AreEqual(a.Select(c=>c.Type+"/"+c.Roll),b.Select(c=>c.Type+"/"+c.Roll));
            Assert.Throws<ArgumentException>(()=>new RewardRule(Mod.Boost,"NULL",-1));
            Assert.Throws<ArgumentException>(()=>new RewardRule((Mod)999,"NULL",0));
        }

        [Test] public void RegionDefinitionJsonRoundTripPreservesGates()
        {
            var a=UnityEngine.ScriptableObject.CreateInstance<RegionRewardDefinition>();
            var b=UnityEngine.ScriptableObject.CreateInstance<RegionRewardDefinition>();
            try
            {
                UnityEngine.JsonUtility.FromJsonOverwrite("{\"regionId\":\"ECHO\",\"entries\":[{\"mod\":\"Echo\",\"minimumDepth\":4,\"universal\":false},{\"mod\":\"Boost\",\"minimumDepth\":0,\"universal\":true}]}",a);
                UnityEngine.JsonUtility.FromJsonOverwrite(UnityEngine.JsonUtility.ToJson(a),b);
                Assert.AreEqual("ECHO",b.RegionId);
                var rules=b.Snapshot();
                Assert.False(rules[0].Allows("ECHO",3));
                Assert.True(rules[0].Allows("ECHO",4));
                Assert.False(rules[0].Allows("NULL",4));
                Assert.True(rules[1].Allows("NULL",0));
                Assert.IsNotEmpty(b.ValidateAt(4,new[]{Mod.Echo,Mod.Boost}));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(a);
                UnityEngine.Object.DestroyImmediate(b);
            }
        }

        [Test] public void RegionPolicyJournalRoundTripKeepsCapturedRules()
        {
            var e=new Expedition(42,false,0);
            var policy=new RegionRunPolicy{regionId="NULL",rules=new[]{
                new RegionRuleRecord{type=Mod.Boost,region="*",minimumDepth=0},
                new RegionRuleRecord{type=Mod.Cool,region="*",minimumDepth=0},
                new RegionRuleRecord{type=Mod.Regen,region="*",minimumDepth=0},
                new RegionRuleRecord{type=Mod.Echo,region="NULL",minimumDepth=4}}};
            e.ConfigureTestRegion(policy);
            policy.rules[3].minimumDepth=99;
            Assert.AreEqual(4,e.Record.regionPolicy.rules[3].minimumDepth);
            e.Record.regionPolicy.regionId="CHANGED";
            e.Record.regionPolicy.rules[3].minimumDepth=99;
            Assert.AreEqual("NULL",e.RegionId);
            Assert.AreEqual(4,e.CaptureRegionPolicy().rules[3].minimumDepth);
            Assert.Throws<InvalidOperationException>(()=>e.ConfigureTestRegion(policy));
            string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
            try
            {
                var slot=new SaveSlot(file);
                slot.Write(e);
                var restored=slot.Load(out var notice);
                Assert.NotNull(restored,notice);
                Assert.AreEqual(2,restored.Record.version);
                Assert.AreEqual("NULL",restored.RegionId);
                Assert.AreEqual(4,restored.Record.regionPolicy.rules[3].minimumDepth);
            }
            finally { foreach(var suffix in new[]{"",".tmp",".bak"}) if(File.Exists(file+suffix)) File.Delete(file+suffix); }
        }

        [Test] public void RegionDepthRecordsRemainIndependentByAiAndRegion()
        {
            var e=new Expedition(42,false,0);
            e.Record.profiles=new[]{
                new AiProfile{aiId="AI-07",regionDepths=new[]{new RegionDepthRecord{regionId="NULL",depth=7}}},
                new AiProfile{aiId="AI-01",regionDepths=new[]{new RegionDepthRecord{regionId="NULL",depth=3},
                    new RegionDepthRecord{regionId="ECHO",depth=9}}}};
            Assert.AreEqual(7,e.RegionBestDepth("AI-07","NULL"));
            Assert.AreEqual(3,e.RegionBestDepth("AI-01","NULL"));
            Assert.AreEqual(9,e.RegionBestDepth("AI-01","ECHO"));
            Assert.AreEqual(0,e.RegionBestDepth("AI-07","ECHO"));
        }

        [Test] public void RegionPreflightRejectsPoolThatCanBecomeIncompatible()
        {
            var e=new Expedition(42,false,0);
            var policy=new RegionRunPolicy{regionId="NULL",rules=new[]{
                new RegionRuleRecord{type=Mod.Boost,region="*",minimumDepth=0},
                new RegionRuleRecord{type=Mod.Cool,region="*",minimumDepth=0},
                new RegionRuleRecord{type=Mod.Power,region="*",minimumDepth=0}}};
            Assert.Throws<InvalidOperationException>(()=>e.ConfigureTestRegion(policy));
            Assert.AreEqual(1,e.Record.version);
            Assert.IsNull(e.RegionId);
        }

        [Test] public void RegionRouteRewardsReplayAfterFirstBattle()
        {
            var e=new Expedition(42,false,0);
            e.ConfigureTestRegion(new RegionRunPolicy{regionId="NULL",rules=new[]{
                new RegionRuleRecord{type=Mod.Boost,region="*",minimumDepth=0},
                new RegionRuleRecord{type=Mod.Cool,region="*",minimumDepth=0},
                new RegionRuleRecord{type=Mod.Regen,region="*",minimumDepth=0},
                new RegionRuleRecord{type=Mod.Echo,region="NULL",minimumDepth=4}}});
            Assert.True(e.Act("0a"));
            Win(e);
            Assert.AreEqual(1,e.Depth);
            Assert.AreNotEqual(Mod.Echo,e.Chips.Last().Type);
            string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));
            try
            {
                var slot=new SaveSlot(file);
                slot.Write(e);
                var restored=slot.Load(out var notice);
                Assert.NotNull(restored,notice);
                Assert.AreEqual(e.Depth,restored.Depth);
                CollectionAssert.AreEqual(e.Chips.Select(c=>c.Type),restored.Chips.Select(c=>c.Type));
                CollectionAssert.AreEqual(e.Hp,restored.Hp);
                Assert.AreEqual(1,restored.RegionBestDepth("AI-07","NULL"));
            }
            finally { foreach(var suffix in new[]{"",".tmp",".bak"}) if(File.Exists(file+suffix)) File.Delete(file+suffix); }
        }

        [Test] public void InstructionPreviewPreservesStageOrderAndSource()
        {
            var card=new Card(0,0,false,false,false,false);
            card.ModSources[Mod.Power]="mod:power:test";
            card.ModSources[Mod.Echo]="mod:echo:test";
            var steps=InstructionCompiler.Describe(card);
            Assert.AreEqual(InstructionStage.Trigger,steps.First().Stage);
            Assert.AreEqual(InstructionStage.Feedback,steps.Last().Stage);
            Assert.AreEqual("mod:power:test",steps.Last().Source);
            CollectionAssert.AreEqual(steps.Select(s=>s.Stage).OrderBy(s=>s),steps.Select(s=>s.Stage));
            Assert.AreEqual(3,InstructionCompiler.Describe(new Card(100,0,false,false,false,false)).Length);
        }

        [Test] public void SwordsAndSwitch()
        {
            var b=Arena();
            Assert.False(b.Play(1));
            Assert.AreEqual(4,b.Energy);
            Assert.True(b.Play(0));
            Assert.False(b.Play(0));
            Assert.True(b.Swap());
            Assert.AreEqual(3,b.Energy);
            Assert.True(b.Swap());
            Assert.True(b.Play(1));
            Assert.AreEqual(3,b.Hits);
            Assert.AreEqual(4895,b.Enemy);
            Assert.False(b.Play(2) && b.Play(3));
            Assert.AreEqual(0,b.Energy);
        }

        [Test] public void ShieldRecordsOnlyAbsorption()
        {
            var b=Arena();
            b.Swap();
            b.Play(0);
            b.End();
            Assert.AreEqual(150,b.Front.Resource);
            Assert.AreEqual(950,b.Front.Hp);
            for(int i=0;i<6;i++)
            {
                foreach(var p in b.Team)
                    Assert.AreEqual(8,p.Hand.Concat(p.Draw).Concat(p.Discard).Concat(p.Exhaust).Select(c=>c.Id).Distinct().Count());
                b.End();
            }
        }

        [Test] public void HotLockCoversTwoFullTurns()
        {
            var b=Arena();
            b.Front.Heat=92;
            b.Play(0);
            Assert.False(b.Play(1));
            for(int i=0;i<2;i++)
            {
                b.End();
                Assert.True(b.Front.Hand.All(c=>b.Block(c)=="冷却中"));
            }
            b.End();
            Assert.True(b.Front.Hand.Any(c=>b.Block(c)==""));
        }

        [Test] public void EquippedEffectsAndCopy()
        {
            var b=Arena(Mod.Boost,Mod.Echo,Mod.Copy,Mod.Trim,Mod.Cool);
            var cards=b.Front.Hand.Concat(b.Front.Draw).ToArray();
            Assert.False(cards.Any(c=>c.Code==5));
            Assert.AreEqual("生成 3 把飞剑",cards.Single(c=>c.Id==8).Info);
            b.Play(0);
            b.Play(1);
            Assert.AreEqual(7,b.Hits);
            Assert.AreEqual(51,b.Front.Heat);
        }

        internal static void Win(Expedition e,bool claim=false)
        {
            int limit=150;
            while(e.Fight!=null && --limit>0)
            {
                var b=e.Fight;
                for(int i=0;i<2 && e.Fight!=null;i++)
                {
                    if(b.Active!=i && !e.Act("swap")) continue;
                    foreach(int code in i==0?new[]{0,0,1}:new[]{7,8,7,11,6})
                    {
                        if(e.Fight==null) break;
                        var card=b.Front.Hand.FirstOrDefault(c=>c.Code==code && b.Block(c)=="");
                        if(card!=null) Assert.True(e.Act("play"+card.Id));
                    }
                }
                if(e.Fight!=null) Assert.True(e.Act("end"));
            }
            Assert.Greater(limit,0);
            Assert.AreEqual(3,e.Offers.Count);
            Assert.True(e.Act(claim?"claim/0/1":"take0"));
            Assert.False(e.Act("take0"));
        }

        [TestCase(42u,false)]
        [TestCase(0u,true)]
        [TestCase(123u,true)]
        public void FullDive(uint seed,bool branching)
        {
            var e=new Expedition(seed,branching,0);
            for(int i=0;i<7;i++)
            {
                Assert.True(e.Act(i+"a"));
                if(e.Fight!=null)
                {
                    Assert.AreEqual(e.Hp[0],e.Fight.Team[0].Hp);
                    Assert.AreEqual(e.Hp[1],e.Fight.Team[1].Hp);
                    Assert.False(e.Act("chip0"));
                    Win(e);
                }
                else if(e.At(Kind.Event)) Assert.True(e.Act("barrier"));
                else
                {
                    if(e.At(Kind.Repair))
                    {
                        Assert.False(e.Act("chip0"));
                        int n=e.Hp[0]<1000?0:1;
                        int before=e.Hp[n];
                        if(before<1000)
                        {
                            Assert.True(e.Act("fix"+n));
                            Assert.AreEqual(Math.Min(1000,before+300),e.Hp[n]);
                            Assert.False(e.Act("fix"+n));
                        }
                    }
                    else
                    {
                        Assert.False(e.Act("fix0"));
                        Assert.True(e.Act("chip0"));
                        Assert.False(e.Chips[0].Equipped);
                        Assert.True(e.Act("chip0"));
                        Assert.True(e.Chips[0].Equipped);
                        Assert.LessOrEqual(e.Power,96);
                    }
                    Assert.True(e.Act("leave"));
                }
            }
            Assert.AreEqual(Phase.Victory,e.Run.Status);
            Assert.GreaterOrEqual(e.Wins,3);
            Assert.False(e.Act("0a"));
        }

        [Test] public void DefeatAndRestart()
        {
            var e=new Expedition(42,false,1);
            e.Act("0a");
            for(int i=0;i<50 && !e.Finished;i++) Assert.True(e.Act("end"));
            Assert.AreEqual(Phase.Defeat,e.Run.Status);
            Assert.False(e.Act("end"));
            Assert.True(new Expedition(42,false,0).Act("0a"));
        }

        [Test] public void ResumeMidFightAndRecoverBackup()
        {
            string file=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".save");
            try
            {
                var slot=new SaveSlot(file);
                var e=new Expedition(42,false,0);
                e.Act("0a");
                e.Act("play0");
                slot.Write(e);
                e.Act("end");
                slot.Write(e);
                var loaded=slot.Load(out var notice);
                Assert.AreEqual("",notice);
                Assert.AreEqual(e.Run.RunId,loaded.Run.RunId);
                Assert.AreEqual(e.Fight.Front.Hp,loaded.Fight.Front.Hp);
                CollectionAssert.AreEqual(e.Fight.Front.Hand.Select(c=>c.Id),loaded.Fight.Front.Hand.Select(c=>c.Id));
                File.WriteAllText(file,"bad");
                var backup=slot.Load(out notice);
                Assert.AreEqual(3,backup.Fight.Front.Resource);
                Assert.IsNotEmpty(notice);
            }
            finally { File.Delete(file); File.Delete(file+".bak"); }
        }
    }
}


