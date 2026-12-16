using System;
using System.IO;
using System.Linq;
using NOEMA.Core;
using NOEMA.Combat;
using NOEMA.Dive;
using NUnit.Framework;

namespace NOEMA.Tests
{
    internal class WorkshopTests
    {
        sealed class Roll : IRandomSource
        {
            public int Next(int limit)=>99;
        }

        static Expedition Start()
        {
            var e=new Expedition(42,false,0);
            Assert.True(e.Act("prepare"));
            Assert.False(e.Act("0a"));
            Assert.AreEqual(26,e.Builds[0].Storage);
            return e;
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void TrialProfilesCompileAndLock(int mode)
        {
            var e=Start();
            for(int i=0;i<2;i++)
            {
                if(mode!=0) Assert.True(e.Act($"build/{i}/profile/{mode}"));
                Assert.True(e.Act($"build/{i}/preset/1"));
                var b=e.Builds[i];
                Assert.AreEqual(3,b.Live.Count());
                Assert.True(b.Live.All(c=>b.Permitted(c.Type)));
                Assert.LessOrEqual(b.Power,b.Supply);
                Assert.AreEqual(mode==2 || mode==3?8:9,b.Deck().Count);
                if(mode==3) Assert.True(b.Deck().Any(c=>c.Refund>0));
            }
            Assert.True(e.Act("deploy"));
            Assert.False(e.Act("build/0/profile/1"));
            Assert.True(e.Act("0a"));
            DemoTests.Win(e);
        }

        [Test]
        public void OwnerCompatibilityAndStructure()
        {
            var e=Start();
            Assert.False(e.Act("build/0/0/4"));
            Assert.False(e.Act("build/0/1/0"));
            Assert.True(e.Act("build/0/2/0"));
            Assert.True(e.Act("build/0/2/2"));
            var b=e.Builds[0];
            Assert.AreEqual(80,b.Power);
            Assert.AreEqual(60,e.Builds[1].Power);
            Assert.AreEqual(0,b.Compile(0).Extra);
            Assert.AreEqual(2,b.Compile(2).Extra);
            Assert.AreEqual(9,b.Deck().Count);
            Assert.AreEqual(0,b.Deck().Last().Extra);
            Assert.AreEqual(9,b.Deck().Select(t=>t.Id).Distinct().Count());
            Assert.False(e.Act("build/0/2/3"));
            Assert.True(e.Act("build/0/6/3"));
            Assert.False(b.Deck().Any(c=>c.Code==5));
            Assert.True(e.Act("build/0/off/3"));
            Assert.True(e.Act("build/0/off/2"));
            Assert.AreEqual(8,b.Deck().Count);
            Assert.True(b.Deck().Any(c=>c.Code==5));
            Assert.False(e.Act("build/0/up/0"));
        }

        [Test]
        public void BothPilotsUseTheirOwnCompiledCards()
        {
            var e=Start();
            Assert.True(e.Act("build/0/preset/1"));
            Assert.True(e.Act("build/1/preset/1"));
            Assert.True(e.Act("build/1/tune/2"));
            Assert.True(e.Act("deploy"));
            Assert.False(e.Act("build/0/off/0"));
            e.Act("0a");
            Assert.True(e.Act("cast/0/0"));
            Assert.AreEqual(5,e.Fight.Front.Resource);
            Assert.True(e.Act("swap"));
            Assert.AreEqual(120,e.Fight.Front.Limit);
            Assert.True(e.Act("cast/0/1"));
            Assert.AreEqual(200,e.Fight.Front.Shield);
            Assert.True(e.Act("cast/2/1"));
            Assert.True(e.Act("cast/1/2"));
            Assert.AreEqual(150,e.Fight.Enemy);
        }

        internal static Expedition ReachStation()
        {
            var e=Start();
            e.Act("build/0/preset/1");
            e.Act("build/1/preset/1");
            e.Act("deploy");
            e.Act("0a");
            DemoTests.Win(e);
            e.Act("1a");
            e.Act("barrier");
            e.Act("2a");
            Assert.False(e.Act("build/0/up/0"));
            e.Act("leave");
            e.Act("3a");
            DemoTests.Win(e);
            Assert.True(e.Act("4a"));
            Assert.False(e.Act("fix0"));
            return e;
        }

        [Test]
        public void UpgradeBudgetAndPity()
        {
            var e=ReachStation();
            int before=e.Data;
            Assert.False(e.Act("build/0/up/0"));
            Assert.AreEqual(before,e.Data);
            Assert.True(e.Act("build/0/tune/1"));
            e.TestRoll=new Roll();
            Assert.True(e.Act("build/0/up/0"));
            Assert.AreEqual(2,e.Chips[0].Level);
            Assert.False(e.Act("build/0/tune/2"));
            Assert.True(e.Act("build/0/up/0"));
            Assert.AreEqual(2,e.Chips[0].Level);
            Assert.AreEqual(5,e.Chips[0].Pity);
            Assert.AreEqual(before-130,e.Data);
            Assert.True(e.Act("build/0/up/0"));
            Assert.AreEqual(3,e.Chips[0].Level);
            Assert.AreEqual(0,e.Chips[0].Pity);
        }

        [Test]
        public void ResumeAndBeatBossWithCustomDecks()
        {
            var e=ReachStation();
            Assert.True(e.Act("build/1/archive/8"));
            Assert.False(e.Act("build/0/archive/8"));
            Assert.True(e.Act("build/0/tune/1"));
            Assert.True(e.Act("build/0/up/0"));
            var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".save");
            try
            {
                var save=new SaveSlot(path);
                save.Write(e);
                var copy=save.Load(out string warning);
                Assert.AreEqual("",warning);
                Assert.AreEqual(e.Data,copy.Data);
                Assert.AreEqual(1,copy.Chips[8].Owner);
                Assert.AreEqual(e.Chips[8].Roll,copy.Chips[8].Roll);
                Assert.AreEqual(3,copy.Builds[0].Compile(0).Extra);
                Assert.True(copy.Act("leave"));
                foreach(string step in new[]{"5a","6a"})
                {
                    Assert.True(copy.Act(step));
                    DemoTests.Win(copy);
                }
                Assert.AreEqual(Phase.Victory,copy.Run.Status);
            }
            finally { File.Delete(path); }
        }
    }
}


