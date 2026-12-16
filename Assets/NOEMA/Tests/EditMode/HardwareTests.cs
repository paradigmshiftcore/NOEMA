using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using NOEMA.Dive;

namespace NOEMA.Tests
{
    internal class HardwareTests
    {
        [Test]
        public void IndependentOpeningOrderAndReset()
        {
            var e=new Expedition(42,false,0);
            e.Act("prepare");
            Assert.False(e.Act("build/0/hardware/0"));
            Assert.True(e.Act("build/0/first/5"));
            Assert.True(e.Act("build/0/first/2"));
            Assert.True(e.Act("build/1/first/7"));
            Assert.False(e.Act("build/1/first/99"));
            var battle=e.CreatePractice();
            CollectionAssert.AreEqual(new[]{2,5,0},battle.Team[0].Hand.Take(3).Select(c=>c.Id));
            CollectionAssert.AreEqual(new[]{7,0,1},battle.Team[1].Hand.Take(3).Select(c=>c.Id));
            Assert.True(e.Act("build/0/5/3"));
            Assert.False(e.Act("build/0/first/5"));
            CollectionAssert.AreEqual(new[]{2,0,1},e.Builds[0].Opening());
            e.Act("build/0/first/-1");
            e.Act("deploy");
            Assert.False(e.Act("build/0/first/4"));
            e.Act("0a");
            CollectionAssert.AreEqual(new[]{0,1,2},e.Fight.Team[0].Hand.Take(3).Select(c=>c.Id));
        }

        [Test]
        public void UpgradingDoesNotHealAndPersists()
        {
            var e=WorkshopTests.ReachStation();
            int hp=e.Hp[0];
            Assert.AreEqual(120,e.Parts);
            Assert.True(e.Act("build/0/hardware/3"));
            Assert.True(e.Act("build/0/hardware/0"));
            Assert.True(e.Act("build/1/hardware/4"));
            Assert.True(e.Act("build/0/first/5"));
            Assert.False(e.Act("build/0/hardware/2"));
            Assert.AreEqual(0,e.Parts);
            Assert.AreEqual(hp,e.Hp[0]);
            Assert.AreEqual(1200,e.CreatePractice().Team[0].Hp);
            var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".save");
            try
            {
                var slot=new SaveSlot(path);
                slot.Write(e);
                var copy=slot.Load(out string note);
                Assert.AreEqual("",note);
                Assert.AreEqual(126,copy.Builds[0].Supply);
                Assert.AreEqual(0,copy.Parts);
                copy.Act("leave");
                copy.Act("5a");
                Assert.AreEqual(hp,copy.Fight.Team[0].Hp);
                Assert.AreEqual(1200,copy.Fight.Team[0].MaxHp);
                Assert.AreEqual(600,copy.Fight.Team[1].ResourceMax);
                Assert.AreEqual(5,copy.Fight.Team[0].Hand[0].Id);
                Assert.False(copy.Act("build/1/hardware/1"));
            }
            finally { File.Delete(path); }
        }

        [Test]
        public void ThermalUpgradesAndSwordLimit()
        {
            var e=WorkshopTests.ReachStation();
            Assert.False(e.Act("build/0/hardware/5"));
            foreach(int i in new[]{1,2,4}) Assert.True(e.Act("build/0/hardware/"+i));
            var b=e.CreatePractice();
            Assert.AreEqual(110,b.Team[0].Limit);
            Assert.AreEqual(17,b.Team[0].Dissipation);
            b.Team[0].Resource=11;
            b.Team[0].Heat=94;
            Assert.True(b.Execute("cast/0/0"));
            Assert.AreEqual(15,b.Team[0].Resource);
            Assert.AreEqual(0,b.Team[0].LockedUntil);
            b.End();
            Assert.AreEqual(85,b.Team[0].Heat);
        }
    }
}
