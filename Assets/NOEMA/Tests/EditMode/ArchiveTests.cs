using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using NOEMA.Dive;
using NOEMA.Combat;

namespace NOEMA.Tests
{
    internal class ArchiveTests
    {
        static Expedition Reload(Expedition e)
        {
            var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".save");
            try
            {
                var slot=new SaveSlot(path);
                slot.Write(e);
                var copy=slot.Load(out var msg);
                Assert.AreEqual("",msg);
                return copy;
            }
            finally { File.Delete(path); }
        }

        static Expedition Start()
        {
            var e=Expedition.Begin(42,false,0,null);
            e.Act("build/0/preset/1");
            e.Act("build/1/preset/1");
            e.Act("deploy");
            e.Act("0a");
            DemoTests.Win(e,true);
            return e;
        }

        [Test]
        public void MemoryBufferRejectsUnapprovedEffectsAndConsumesOnce()
        {
            var b=new MemoryBuffer(1);
            var effect=new MemoryEffect("native","damage","enemy",100);
            Assert.False(b.TryRecord(effect,e=>false));
            Assert.True(b.TryRecord(effect,e=>true));
            Assert.False(b.TryRecord(effect,e=>true));
            Assert.True(b.TryTake(0,out var taken));
            Assert.AreSame(effect,taken);
            Assert.False(b.TryTake(0,out _));
        }

        [Test]
        public void InfectionCombinationTracksStacksWithoutPartialConsumption()
        {
            var s=new InfectionState();
            s.Add(3,2,2);
            Assert.AreEqual(InfectionCombination.Erosion|InfectionCombination.Replication|InfectionCombination.Obstruction,s.Combination);
            Assert.False(s.TryConsume(3,3,0));
            Assert.AreEqual(3,s.Erosion);
            Assert.True(s.TryConsume(0,2,0));
            Assert.AreEqual(InfectionCombination.Erosion|InfectionCombination.Obstruction,s.Combination);
        }

        [Test]
        public void ThermalHistoryUsesFrameLimitAndBoundedSamples()
        {
            var h=new ThermalHistory(2);
            h.Record(1,35,65);
            h.Record(2,65,150);
            h.Record(3,150,180);
            Assert.AreEqual(2,h.Snapshot().Length);
            Assert.AreEqual(2,h.Snapshot()[0].Turn);
            Assert.False(ThermalHistory.AtLimit(150,180));
            Assert.True(ThermalHistory.AtLimit(180,180));
        }

        [Test]
        public void VeraTestBattleUsesTemperatureForDamageAndCooling()
        {
            var b=new Battle(42,5000,0,1,1000,1000,new System.Collections.Generic.HashSet<Mod>(),testVera:true);
            Assert.AreEqual(180,b.Front.Limit);
            Assert.True(b.Play(b.Front.Hand.First(c=>c.Code==19).Id));
            Assert.AreEqual(65,b.Front.Heat);
            Assert.True(b.Play(b.Front.Hand.First(c=>c.Code==20).Id));
            Assert.AreEqual(4870,b.Enemy);
            Assert.AreEqual(75,b.Front.Heat);
            Assert.True(b.Play(b.Front.Hand.First(c=>c.Code==21).Id));
            Assert.AreEqual(15,b.Front.Heat);
            Assert.AreEqual(3,b.ThermalSamples.Length);
        }

        [Test]
        public void IrisTestBattleAppliesThreeStacksAndTicksErosion()
        {
            var b=new Battle(42,5000,0,1,1000,1000,new System.Collections.Generic.HashSet<Mod>(),testIris:true);
            foreach(int code in new[]{16,17,18})
                Assert.True(b.Play(b.Front.Hand.First(c=>c.Code==code).Id));
            Assert.AreEqual(1,b.Energy);
            Assert.AreEqual(3,b.Erosion);
            Assert.AreEqual(2,b.Replication);
            Assert.AreEqual(2,b.Obstruction);
            Assert.AreEqual((InfectionCombination)7,b.Infection);
            Assert.AreEqual(5000,b.Enemy);
            Assert.True(b.End());
            Assert.AreEqual(4970,b.Enemy);
            Assert.True(b.End());
            Assert.AreEqual(4940,b.Enemy);
        }

        [Test]
        public void EchoTestBattleReadsAndMirrorsAllyDamage()
        {
            var b=new Battle(42,5000,0,0,1000,1000,new System.Collections.Generic.HashSet<Mod>(),testEcho:true);
            Assert.True(b.Play(b.Front.Hand.First(c=>c.Code==0).Id));
            Assert.True(b.Play(b.Front.Hand.First(c=>c.Code==1).Id));
            Assert.AreEqual(4895,b.Enemy);
            Assert.True(b.Swap());
            Assert.True(b.Play(b.Front.Hand.First(c=>c.Code==14).Id));
            Assert.AreEqual(105,b.Memories.Single().Amount);
            Assert.True(b.End());
            b.Front.Hand.Clear();
            b.Front.Hand.Add(new Card(99,15,false,false,false,false));
            Assert.True(b.Play(99));
            Assert.AreEqual(4822,b.Enemy);
            Assert.IsEmpty(b.Memories);
        }

        [Test]
        public void NyxTestBattleResolvesDelayedAttackAfterTwoTurns()
        {
            var b=new Battle(42,5000,0,1,1000,1000,new System.Collections.Generic.HashSet<Mod>(),testNyx:true);
            Assert.AreEqual("NYX-02",b.Front.Frame.Id);
            var future=b.Front.Hand.First(c=>c.Code==13);
            Assert.True(b.Play(future.Id));
            Assert.AreEqual(2,b.Energy);
            Assert.AreEqual(5000,b.Enemy);
            Assert.AreEqual(3,b.PendingPredictions.Single().DueTurn);
            Assert.True(b.Swap());
            Assert.True(b.End());
            Assert.AreEqual(5000,b.Enemy);
            Assert.True(b.End());
            Assert.AreEqual(4700,b.Enemy);
            Assert.IsEmpty(b.PendingPredictions);
            Assert.True(b.End());
            Assert.AreEqual(4700,b.Enemy);
        }

        [Test]
        public void NativeTargetsPreserveAllDemoCardRules()
        {
            for(int code=0;code<12;code++)
            {
                var card=new Card(code,code,false,false,false,false);
                Assert.AreEqual(new[]{1,7,11}.Contains(code),Battle.Attack(card));
                Assert.AreEqual(new[]{3,6,9}.Contains(code),Battle.Support(card));
            }
            Assert.Throws<ArgumentOutOfRangeException>(()=>NativeSkillTargets.For(22));
        }

        [Test]
        public void BattlePilotsUseStableCatalogIdentity()
        {
            var b=new Battle(42,5000,100,0,1000,1000,new System.Collections.Generic.HashSet<Mod>());
            Assert.AreSame(FrameCatalog.Find("REI-07"),b.Front.Frame);
            Assert.True(b.Swap());
            Assert.AreSame(FrameCatalog.Find("AEGIS-01"),b.Front.Frame);
            Assert.True(b.Swap());
            Assert.AreSame(FrameCatalog.Find("REI-07"),b.Front.Frame);
        }

        [Test]
        public void FrameCatalogKeepsSixDistinctIdentities()
        {
            var frames=FrameCatalog.All();
            Assert.AreEqual(6,frames.Select(f=>f.Id).Distinct().Count());
            Assert.AreEqual(2,frames.Count(f=>f.DemoPlayable));
            Assert.AreEqual(NativeMechanism.Prediction,FrameCatalog.Find("NYX-02").Mechanism);
            Assert.IsNull(FrameCatalog.Find("unknown"));
        }

        [Test]
        public void PredictionQueueResolvesDueEntriesOnceInStableOrder()
        {
            var q=new PredictionQueue();
            var later=q.Schedule("NYX-02","enemy",1,3,300);
            var first=q.Schedule("NYX-02","enemy",1,2,180);
            var second=q.Schedule("NYX-02","enemy",2,1,100);
            Assert.IsEmpty(q.TakeDue(2));
            CollectionAssert.AreEqual(new[]{first.Id,second.Id},q.TakeDue(3).Select(p=>p.Id));
            Assert.IsEmpty(q.TakeDue(3));
            Assert.AreEqual(later.Id,q.TakeDue(4).Single().Id);
            Assert.IsEmpty(q.Snapshot());
            Assert.Throws<ArgumentException>(()=>q.Schedule("NYX-02","enemy",1,0,100));
        }

        [Test]
        public void FrameBindingsRejectConflictsAndPreserveExistingAssignment()
        {
            var bindings=new FrameBindings(new[]{"AI-07","AI-01"},new[]{"REI-07","AEGIS-01"});
            Assert.True(bindings.TryBind("AI-07","REI-07",false,(ai,frame)=>true));
            Assert.False(bindings.TryBind("AI-01","REI-07",false,(ai,frame)=>true));
            Assert.False(bindings.TryBind("AI-07","AEGIS-01",true,(ai,frame)=>true));
            Assert.False(bindings.TryBind("AI-07","AEGIS-01",false,(ai,frame)=>false));
            Assert.AreEqual("REI-07",bindings.FrameOf("AI-07"));
            Assert.True(bindings.TryBind("AI-07","AEGIS-01",false,(ai,frame)=>true));
            Assert.IsNull(bindings.AiOf("REI-07"));
            Assert.True(bindings.TryBind("AI-01","REI-07",false,(ai,frame)=>true));
            Assert.False(bindings.TryUnbind("AI-01",true));
            Assert.True(bindings.TryUnbind("AI-01",false));
            Assert.IsNull(bindings.FrameOf("AI-01"));
            Assert.AreEqual(1,bindings.Snapshot().Length);
        }

        [Test]
        public void HomeRosterSeparatesBorrowedAndArchivedModules()
        {
            var e=Start();
            var rows=HomeRoster.Read(e);
            Assert.AreEqual(2,rows.Length);
            Assert.AreEqual("AI-07",rows[0].AiId);
            Assert.AreEqual("AEGIS-01",rows[1].FrameId);
            Assert.AreEqual(0,rows[0].ArchivedCount);
            Assert.AreEqual(1,rows[1].ArchivedCount);
            Assert.AreEqual(e.Chips[8].GB,rows[1].Storage);
            Assert.True(rows[1].InExpedition);
            var next=Expedition.Begin(43,false,0,e);
            Assert.AreEqual(1,HomeRoster.Read(next)[1].ArchivedCount);
            Assert.False(HomeRoster.Read(next)[1].InExpedition);
        }

        [Test]
        public void PersonalArchivesPersistThroughDefeatAndRestart()
        {
            var e=Start();
            Assert.False(e.Act("claim/0/0"));
            Assert.True(e.Chips[8].Stored);
            Assert.AreEqual(1,e.Chips[8].Owner);
            Assert.False(e.Chips[8].Equipped);
            Assert.AreEqual(0,e.Builds[0].Storage);
            Assert.True(e.Act("1a"));
            Assert.True(e.Act("salvage"));
            Assert.False(e.Act("claim/0/2"));
            Assert.AreEqual(3,e.Offers.Count);
            Assert.True(e.Act("claim/1/0"));
            e.Act("2a"); e.Act("leave"); e.Act("3a");
            while(e.Fight!=null) e.Act("end");
            Assert.AreEqual(Phase.Defeat,e.Run.Status);
            var next=Reload(Expedition.Begin(43,true,1,Reload(e)));
            for(int i=0;i<2;i++)
            {
                Assert.AreEqual(e.Builds[i].Storage,next.Builds[i].Storage);
                Assert.AreEqual(e.Builds[i].Owned.Last().Key,next.Builds[i].Owned.Last().Key);
            }
            Assert.AreEqual(3,next.BestDepth);
            Assert.AreEqual(0,next.Depth);
            Assert.AreEqual(10,next.Chips.Count);
        }

        static RegionRunPolicy Region(string id)=>new RegionRunPolicy{regionId=id,rules=new[]{
            new RegionRuleRecord{type=Mod.Boost,region="*",minimumDepth=0},
            new RegionRuleRecord{type=Mod.Cool,region="*",minimumDepth=0},
            new RegionRuleRecord{type=Mod.Regen,region="*",minimumDepth=0},
            new RegionRuleRecord{type=Mod.Echo,region=id,minimumDepth=4}}};

        [Test]
        public void ModernRegionRouteArchivesAndReplaysAcrossRuns()
        {
            var e=Expedition.Begin(42,false,0,null,Region("NULL"));
            Assert.True(e.Act("build/0/preset/1"));
            Assert.True(e.Act("build/1/preset/1"));
            Assert.True(e.Act("deploy"));
            Assert.True(e.Act("0a"));
            DemoTests.Win(e,true);
            Assert.AreEqual(1,e.Depth);
            Assert.AreEqual(1,e.Chips[8].Owner);
            Assert.AreNotEqual(Mod.Echo,e.Chips[8].Type);
            Assert.True(e.Act("1a"));
            Assert.True(e.Act("barrier"));
            Assert.True(e.Act("2a"));
            Assert.True(e.Act("leave"));
            Assert.True(e.Act("3a"));
            while(e.Fight!=null) Assert.True(e.Act("end"));
            Assert.AreEqual(3,e.Depth);
            var loaded=Reload(e);
            var next=Reload(Expedition.Begin(43,false,1,loaded,Region("ECHO")));
            Assert.AreEqual(3,next.RegionBestDepth("AI-07","NULL"));
            Assert.AreEqual(3,next.RegionBestDepth("AI-01","NULL"));
            Assert.AreEqual(0,next.RegionBestDepth("AI-01","ECHO"));
            Assert.AreEqual(loaded.Chips[8].Key,next.Chips[8].Key);
            Assert.False(next.Chips[8].Equipped);
            Assert.AreEqual(2,next.Record.version);
        }

        [Test]
        public void RegionSevenFloorRouteReplaysAndContinues()
        {
            var e=Expedition.Begin(42,false,0,null,Region("NULL"));
            Assert.True(e.Act("build/0/preset/1"));
            Assert.True(e.Act("build/1/preset/1"));
            Assert.True(e.Act("deploy"));
            for(int floor=0;floor<7;floor++)
            {
                Assert.True(e.Act(floor+"a"));
                if(e.Fight!=null)
                {
                    DemoTests.Win(e,true);
                    if(floor<4) Assert.AreNotEqual(Mod.Echo,e.Chips.Last().Type);
                }
                else if(floor==1) Assert.True(e.Act("barrier"));
                else
                {
                    if(floor==4) Assert.True(e.Act("build/0/train/2"));
                    Assert.True(e.Act("leave"));
                }
                e=Reload(e);
                Assert.AreEqual(floor+1,e.Depth);
                Assert.AreEqual(floor+1,e.RegionBestDepth("AI-07","NULL"));
            }
            Assert.True(e.BossChoice);
            var exit=Reload(e);
            Assert.True(exit.Act("return"));
            var next=Reload(Expedition.Begin(43,false,1,exit,Region("ECHO")));
            Assert.AreEqual(7,next.RegionBestDepth("AI-07","NULL"));
            Assert.AreEqual(0,next.RegionBestDepth("AI-07","ECHO"));
            Assert.True(e.Act("deeper"));
            e=Reload(e);
            Assert.AreEqual(7,e.Depth);
            Assert.AreEqual("NULL",e.RegionId);
            Assert.True(e.Act("0a"));
            Assert.AreEqual(345,e.Fight.MaxHp);
        }

        [Test]
        public void BossAllowsReturnOrNextSector()
        {
            var e=Start();
            e.Act("1a"); e.Act("barrier"); e.Act("2a"); e.Act("leave");
            e.Act("3a"); DemoTests.Win(e,true);
            e.Act("4a"); e.Act("build/0/train/2"); e.Act("leave");
            e.Act("5a"); DemoTests.Win(e,true);
            e.Act("6a"); DemoTests.Win(e,true);
            Assert.True(e.BossChoice);
            var exit=Reload(e);
            Assert.True(exit.Act("return"));
            Assert.False(Reload(exit).BossChoice);
            var next=Expedition.Begin(1,false,1,exit);
            Assert.AreEqual(5,next.Builds[0].AttackBonus);
            Assert.AreEqual(7,next.BestDepth);
            int[] hp=e.Hp.ToArray();
            Assert.True(e.Act("deeper"));
            Assert.False(e.Act("deeper"));
            var deep=Reload(e);
            Assert.AreEqual(7,deep.Depth);
            Assert.AreEqual(1,deep.Sector);
            Assert.AreEqual(e.Run.RunId,deep.Run.RunId);
            CollectionAssert.AreEqual(hp,deep.Hp);
            Assert.True(deep.Act("0a"));
            Assert.AreEqual(345,deep.Fight.MaxHp);
            Assert.AreEqual(5,deep.Fight.Team[0].AttackBonus);
        }
    }
}
