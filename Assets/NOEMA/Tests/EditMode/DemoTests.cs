using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;
using NOEMA.Combat;
using NOEMA.Dive;

namespace NOEMA.Tests
{
    internal class DemoTests
    {
        static Battle Arena(params Mod[] mods)=>new Battle(42,5000,200,0,1000,1000,new HashSet<Mod>(mods));

        [Test] public void CombatTraceIsDeterministicAndRejectedCommandsDoNotRecord()
        {
            var a=Arena(Mod.Echo);
            var b=Arena(Mod.Echo);
            foreach(var battle in new[]{a,b})
            {
                Assert.False(battle.Play(1));
                Assert.AreEqual(0,battle.Trace.Count);
                Assert.True(battle.Play(0));
                Assert.True(battle.Play(1));
                Assert.True(battle.Swap());
                Assert.True(battle.End());
                Assert.AreEqual(4,battle.Trace.Count(e=>e.Parent==0));
                foreach(var e in battle.Trace.Where(e=>e.Parent!=0))
                {
                    Assert.Less(e.Parent,e.Id);
                    Assert.AreEqual(battle.Trace.Single(p=>p.Id==e.Parent).Depth+1,e.Depth);
                    Assert.LessOrEqual(e.Depth,Battle.MaxEventDepth);
                }
                Assert.AreEqual(4,battle.Trace.Last().Energy);
            }
            CollectionAssert.AreEqual(a.Trace.Select(e=>$"{e.Id}/{e.Parent}/{e.Kind}/{e.Turn}/{e.Source}/{e.Target}/{e.CardId}/{e.Energy}/{e.Heat}/{e.Resource}/{e.EnemyHp}"),
                b.Trace.Select(e=>$"{e.Id}/{e.Parent}/{e.Kind}/{e.Turn}/{e.Source}/{e.Target}/{e.CardId}/{e.Energy}/{e.Heat}/{e.Resource}/{e.EnemyHp}"));
        }

        [Test] public void SwordHitsPreserveAggregateDamageAndParentChain()
        {
            var b=Arena(Mod.Boost,Mod.Echo);
            b.Front.AttackBonus=13;
            Assert.True(b.Play(0));
            Assert.True(b.Play(1));
            Assert.AreEqual(7,b.Hits);
            Assert.AreEqual(5000-7*35*113/100,b.Enemy);
            var batch=b.Trace.Single(e=>e.Kind=="SwordBatch");
            Assert.AreEqual(5,b.Trace.Count(e=>e.Parent==batch.Id && e.Kind=="SwordHit"));
            Assert.AreEqual(2,b.Trace.Count(e=>e.Parent==batch.Id && e.Kind=="AdditionalSwordHit"));
            Assert.AreEqual(3,b.Trace.Last(e=>e.Kind=="AdditionalSwordHit").Depth);
        }

        [Test] public void RefundCapIsSharedAndResetsNextTurn()
        {
            var b=Arena(Mod.Power);
            for(int i=0;i<3;i++)
            {
                if(i==1) Assert.True(b.Swap());
                var p=b.Front;
                p.Resource=10;
                var card=new Card(100+i,5,false,false,false,true);
                p.Hand.Add(card);
                Assert.True(b.Play(card.Id));
            }
            Assert.AreEqual(2,b.RefundedThisTurn);
            Assert.AreEqual(6,b.Energy);
            Assert.True(b.End());
            Assert.AreEqual(0,b.RefundedThisTurn);
            Assert.AreEqual(4,b.Energy);
        }

        [Test] public void CustomCardRulesRequireNoBattleSwitch()
        {
            var b=Arena();
            var custom=new Card(200,900,"test","test",1,0,
                new CardRule(TargetRule.Ally,(c,p,t,r)=>t.Shield+=77,exhaust:true));
            b.Front.Hand.Add(custom);
            Assert.True(b.Play(200,1));
            Assert.AreEqual(77,b.Team[1].Shield);
            Assert.Contains(custom,b.Front.Exhaust);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void AutomaticEffectPaysCostsAndRespectsHeat(bool overheated)
        {
            var b=Arena();
            var follow=new Card(201,901,"follow","test",1,5,
                new CardRule(TargetRule.Enemy,(c,p,t,r)=>{p.Resource--;r.Damage=30;r.FollowUps.Add(c);},
                    (p,t)=>p.Resource<1?"resource":""));
            var root=new Card(200,900,"root","test",1,overheated?65:0,
                new CardRule(TargetRule.Self,(c,p,t,r)=>{p.Resource=2;r.FollowUps.Add(follow);r.FollowUps.Add(follow);}));
            b.Front.Hand.Add(root);
            Assert.True(b.Play(200));
            Assert.AreEqual(overheated?3:2,b.Energy);
            Assert.AreEqual(overheated?2:1,b.Front.Resource);
            Assert.AreEqual(overheated?5000:4970,b.Enemy);
            Assert.AreEqual(overheated?1:2,b.EffectsExecuted);
            Assert.AreEqual(overheated?0:1,b.Trace.Count(e=>e.Kind=="AutomaticEffect"));
        }

        [Test] public void ExecutionBudgetRejectsExcessDepthAndCount()
        {
            var budget=new EffectBudget();
            Assert.False(budget.TryEnter(EffectBudget.DepthLimit+1));
            for(int i=0;i<EffectBudget.Limit;i++) Assert.True(budget.TryEnter(0));
            Assert.False(budget.TryEnter(0));
            Assert.AreEqual(EffectBudget.Limit,budget.Used);
        }

        [Test] public void AutomaticHitsUseSharedSettlementWithoutExtraFeedback()
        {
            var b=Arena();
            var follow=new Card(201,901,"follow","test",1,5,
                new CardRule(TargetRule.Enemy,(c,p,t,r)=>{r.Hits=100;r.OriginalHits=100;r.Damage=100;}));
            follow.Refund=2;
            var root=new Card(200,900,"root","test",1,0,
                new CardRule(TargetRule.Enemy,(c,p,t,r)=>{r.Hits=100;r.OriginalHits=100;r.Damage=100;r.FollowUps.Add(follow);}));
            root.Refund=1;
            b.Front.Hand.Add(root);
            Assert.True(b.Play(200));
            Assert.AreEqual(4800,b.Enemy);
            Assert.AreEqual(3,b.Energy);
            Assert.AreEqual(1,b.RefundedThisTurn);
            Assert.LessOrEqual(b.Trace.Count,Battle.EventBudget);
            Assert.AreEqual(2,b.Trace.Count(e=>e.Kind=="SwordBatch"));
            Assert.AreEqual(1,b.Trace.Count(e=>e.Kind=="AutomaticEffect"));
        }

        [Test] public void ComposedEffectsAndProtocolStateAreIsolated()
        {
            var b=Arena();
            var rule=new CardRule(TargetRule.Self,EffectResult.Compose(
                (c,p,t,r)=>p.SetProtocolValue("nyx.queue",p.ProtocolValue("nyx.queue")+1),
                (c,p,t,r)=>p.Shield+=p.ProtocolValue("nyx.queue")*10));
            b.Front.Hand.Add(new Card(200,900,"test","test",0,0,rule));
            Assert.True(b.Play(200));
            Assert.AreEqual(1,b.Team[0].ProtocolValue("nyx.queue"));
            Assert.AreEqual(0,b.Team[1].ProtocolValue("nyx.queue"));
            Assert.AreEqual(10,b.Team[0].Shield);
        }

        [Test] public void StatusStacksExpireAndRemainIsolated()
        {
            var b=Arena();
            var rule=new CardRule(TargetRule.Ally,(c,p,t,r)=>{
                r.StatusGrants.Add(new StatusGrant("test.mark",3,5,StatusLifetime.Turn,2,true));
                r.StatusGrants.Add(new StatusGrant("test.mark",3,5,StatusLifetime.Turn,2,true));
                r.StatusGrants.Add(new StatusGrant("test.memory",1,1,StatusLifetime.Battle));
            });
            b.Front.Hand.Add(new Card(200,900,"test","test",0,0,rule));
            Assert.True(b.Play(200,1));
            Assert.AreEqual(5,b.Team[1].Statuses.Stacks("test.mark"));
            Assert.AreEqual(0,b.Team[0].Statuses.Stacks("test.mark"));
            Assert.True(b.Team[1].Statuses.Consume("test.mark",2));
            Assert.False(b.Team[1].Statuses.Consume("test.mark",4));
            Assert.True(b.End());
            Assert.AreEqual(3,b.Team[1].Statuses.Stacks("test.mark"));
            Assert.True(b.End());
            Assert.AreEqual(0,b.Team[1].Statuses.Stacks("test.mark"));
            Assert.AreEqual(1,b.Team[0].Statuses.Stacks("test.memory"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void DelayedCardKeepsOwnerAndChecksHeat(bool overheated)
        {
            var b=Arena();
            var follow=new Card(201,901,"follow","test",2,5,
                new CardRule(TargetRule.Enemy,(c,p,t,r)=>r.Damage=70));
            var root=new Card(200,900,"root","test",1,overheated?65:0,
                new CardRule(TargetRule.Self,(c,p,t,r)=>r.Delays.Add(new DelayRequest(follow,1))));
            b.Front.Hand.Add(root);
            Assert.True(b.Play(200));
            Assert.AreEqual(1,b.PendingCards);
            Assert.True(b.Swap());
            Assert.True(b.End());
            Assert.AreEqual(0,b.PendingCards);
            Assert.AreEqual(1,b.Active);
            Assert.AreEqual(overheated?5000:4930,b.Enemy);
            Assert.AreEqual(overheated?4:2,b.Energy);
            Assert.AreEqual(overheated?0:70,b.Team[0].DamageDealt);
            Assert.AreEqual(0,b.Team[1].DamageDealt);
        }

        [Test] public void ReactionsAreOrderedBoundedAndKeepCausalSource()
        {
            var b=Arena();
            var reply=new Card(200,900,"reply","test",1,0,
                new CardRule(TargetRule.Enemy,(c,p,t,r)=>r.Damage=20));
            Assert.True(b.RegisterReaction(new ReactionRule("first","Damage",1,e=>reply)));
            Assert.False(b.RegisterReaction(new ReactionRule("first","Damage",1,e=>reply)));
            Assert.True(b.RegisterReaction(new ReactionRule("second","Damage",1,e=>reply)));
            Assert.True(b.Play(0));
            Assert.AreEqual(2,b.Energy);
            Assert.AreEqual(4980,b.Enemy);
            var reaction=b.Trace.Single(e=>e.Kind=="ReactionCast");
            Assert.AreEqual(1,reaction.Source);
            Assert.AreEqual("Damage",b.Trace.Single(e=>e.Id==reaction.Cause).Kind);
            Assert.True(b.RemoveReaction(1,"first"));
            Assert.True(b.RemoveReaction(1,"second"));
            Assert.False(b.RemoveReaction(1,"second"));
        }

        [Test] public void EnemyStatusExpiresWithoutChangingPilotState()
        {
            var b=Arena();
            var c=new Card(200,900,"mark","test",0,0,new CardRule(TargetRule.Enemy,
                (card,p,t,r)=>r.StatusGrants.Add(new StatusGrant("infection",2,5,StatusLifetime.Turn,1,true))));
            b.Front.Hand.Add(c);
            Assert.True(b.Play(200));
            Assert.AreEqual(2,b.EnemyStatuses.Stacks("infection"));
            Assert.AreEqual(0,b.Front.Statuses.Stacks("infection"));
            Assert.True(b.End());
            Assert.AreEqual(0,b.EnemyStatuses.Stacks("infection"));
        }

        [Test] public void DataCardCompilesAndCatalogIsolatesDefinitions()
        {
            var b=Arena();
            var definition=new CardDefinition{Key="test.combo",Name="combo",Code=900,Cost=1,Heat=5,Target=TargetRule.Enemy};
            definition.Effects.Add(new EffectSpec{Operation=EffectOperation.SpendResource,Amount=2});
            definition.Effects.Add(new EffectSpec{Operation=EffectOperation.Damage,Amount=80});
            definition.Effects.Add(new EffectSpec{Operation=EffectOperation.Status,Amount=2,Cap=5,StatusKey="mark",ToRecipient=true});
            var catalog=new CardCatalog();
            Assert.True(catalog.Add(definition));
            Assert.False(catalog.Add(definition));
            definition.Effects[1].Amount=999;
            var card=catalog.Create("test.combo",200);
            b.Front.Hand.Add(card);
            Assert.False(b.Play(200));
            b.Front.Resource=2;
            Assert.True(b.Play(200));
            Assert.AreEqual(4920,b.Enemy);
            Assert.AreEqual(0,b.Front.Resource);
            Assert.AreEqual(2,b.EnemyStatuses.Stacks("mark"));
            Assert.AreEqual("test.combo",card.DefinitionKey);
            Assert.AreEqual(201,catalog.Create("test.combo",201).Id);
        }

        [Test] public void InvalidDataCardIsRejectedBeforeExecution()
        {
            var definition=new CardDefinition{Key="bad",Name="bad",Target=TargetRule.Self};
            definition.Effects.Add(new EffectSpec{Operation=EffectOperation.Damage,Amount=10});
            Assert.Throws<ArgumentException>(()=>definition.Create(200));
            definition.Target=TargetRule.Enemy;
            definition.Effects[0].Amount=-1;
            Assert.Throws<ArgumentException>(()=>definition.Create(200));
        }

        [Test] public void DataLoadoutSlotsProduceIndependentUnmodifiedCopies()
        {
            var chips=new System.Collections.Generic.List<Chip>();
            var loadout=new Loadout(0,chips);
            var catalog=new CardCatalog();
            var definition=new CardDefinition{Key="test.slot",Name="slot",Code=900,Cost=1,Heat=10,Target=TargetRule.Enemy};
            definition.Effects.Add(new EffectSpec{Operation=EffectOperation.Damage,Amount=80});
            Assert.True(catalog.Add(definition));
            Assert.False(loadout.BindDefinition(0,catalog,"missing"));
            Assert.True(loadout.BindDefinition(0,catalog,"test.slot"));
            chips.Add(new Chip(Mod.Cool){Owner=0,Stored=true,Equipped=true,Target=0,Serial=10});
            chips.Add(new Chip(Mod.Copy){Owner=0,Stored=true,Equipped=true,Target=0,Serial=11});
            var deck=loadout.Deck();
            var original=deck.Single(c=>c.Id==0);
            var copy=deck.Single(c=>c.Id==111);
            Assert.AreEqual("test.slot",original.DefinitionKey);
            Assert.AreEqual(original.DefinitionKey,copy.DefinitionKey);
            Assert.AreEqual(5,original.Heat);
            Assert.AreEqual(10,copy.Heat);
            Assert.False(loadout.BindDefinition(0,catalog,"test.slot"));
        }

        [Test] public void CardLibraryAssetValidatesDuplicateDefinitions()
        {
            var asset=UnityEngine.ScriptableObject.CreateInstance<CardLibraryAsset>();
            try
            {
                var definition=new CardDefinition{Key="asset.test",Name="test",Target=TargetRule.Enemy};
                definition.Effects.Add(new EffectSpec{Operation=EffectOperation.Damage,Amount=10});
                asset.definitions.Add(definition);
                Assert.True(asset.BuildCatalog().Contains("asset.test"));
                asset.definitions.Add(definition);
                Assert.Throws<InvalidOperationException>(()=>asset.BuildCatalog());
            }
            finally { UnityEngine.Object.DestroyImmediate(asset); }
        }

        [Test] public void FrameDeckAssetBuildsPlayableIndependentDecks()
        {
            var library=UnityEngine.ScriptableObject.CreateInstance<CardLibraryAsset>();
            var frame=UnityEngine.ScriptableObject.CreateInstance<FrameDeckAsset>();
            try
            {
                var definition=new CardDefinition{Key="frame.attack",Name="test",Target=TargetRule.Enemy,Cost=1};
                definition.Effects.Add(new EffectSpec{Operation=EffectOperation.Damage,Amount=80});
                library.definitions.Add(definition);
                frame.frameKey="test.frame"; frame.library=library;
                for(int i=0;i<8;i++) frame.slots.Add("frame.attack");
                var first=frame.CreateLoadout(0);
                var second=frame.CreateLoadout(1);
                var b=new Battle(1,5000,0,0,1000,1000,new System.Collections.Generic.HashSet<Mod>(),builds:new[]{first,second});
                Assert.True(b.Play(0));
                Assert.AreEqual(4920,b.Enemy);
                Assert.True(b.Team[1].Hand.Exists(c=>c.Id==0));
                frame.slots[0]="missing";
                Assert.Throws<System.InvalidOperationException>(()=>frame.CreateLoadout(0));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(frame);
                UnityEngine.Object.DestroyImmediate(library);
            }
        }

        [Test] public void TriggerModAssetExecutesOnSwapAndPaysEnergy()
        {
            var library=UnityEngine.ScriptableObject.CreateInstance<CardLibraryAsset>();
            var mod=UnityEngine.ScriptableObject.CreateInstance<TriggerModAsset>();
            try
            {
                var definition=new CardDefinition{Key="mod.attack",Name="test",Target=TargetRule.Enemy,Cost=1};
                definition.Effects.Add(new EffectSpec{Operation=EffectOperation.Damage,Amount=80});
                library.definitions.Add(definition);
                mod.key="test.swap"; mod.trigger=ModTrigger.Swap; mod.library=library; mod.cardKey="mod.attack";
                var b=new Battle(1,5000,0,0,1000,1000,new System.Collections.Generic.HashSet<Mod>());
                Assert.True(b.RegisterReaction(mod.Compile(1,10000)));
                Assert.True(b.Swap());
                Assert.AreEqual(4920,b.Enemy);
                Assert.AreEqual(3,b.Energy);
                Assert.True(b.Swap());
                Assert.True(b.Swap());
                Assert.AreEqual(4920,b.Enemy);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(mod);
                UnityEngine.Object.DestroyImmediate(library);
            }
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


