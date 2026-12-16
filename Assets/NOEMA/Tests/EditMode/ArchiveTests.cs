using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using NOEMA.Dive;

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
