using System.Collections.Generic;
using NUnit.Framework;
using NOEMA.Combat;
using NOEMA.Dive;

namespace NOEMA.Tests
{
    internal class TargetTests
    {
        [Test]
        public void WrongTargetLeavesHandAndResourcesIntact()
        {
            var e=new Expedition(42,false,0);
            e.Act("0a");
            var b=e.Fight;
            Assert.False(e.Act("cast/0/1"));
            Assert.False(e.Act("cast/0/2"));
            Assert.False(e.Act("cast/0/-1"));
            Assert.AreEqual(4,b.Energy);
            Assert.AreEqual(5,b.Front.Hand.Count);
            Assert.True(e.Act("cast/0/0"));
            Assert.False(e.Act("cast/1/0"));
            Assert.False(e.Act("cast/1/1"));
            Assert.AreEqual(3,b.Front.Resource);
            Assert.True(e.Act("cast/1/2"));
            Assert.AreEqual(195,b.Enemy);
            Assert.False(e.Act("cast/1/2"));
        }

        [TestCase(0)]
        [TestCase(1)]
        public void ShieldCanProtectEitherPilot(int target)
        {
            var e=new Expedition(42,false,0);
            e.Act("0a");
            Assert.True(e.Act("swap"));
            Assert.False(e.Act("cast/0/2"));
            Assert.True(e.Act("cast/0/"+target));
            Assert.AreEqual(150,e.Fight.Team[target].Shield);
            Assert.AreEqual(0,e.Fight.Team[1-target].Shield);
            Assert.AreEqual(3,e.Fight.Energy);
            Assert.AreEqual(5,e.Fight.Team[0].Hand.Count);
            Assert.AreEqual(4,e.Fight.Team[1].Hand.Count);
        }

        [Test]
        public void RepairCannotReviveOrOverheal()
        {
            var b=new Battle(42,500,80,1,940,1000,new HashSet<Mod>());
            var p=b.Front;
            p.Hand.Add(new Card(55,9,false,false,false,false));
            Assert.True(b.Play(2,1));
            Assert.False(b.Play(55,1));
            Assert.True(b.Play(55,0));
            Assert.AreEqual(1000,b.Team[0].Hp);
            Assert.AreEqual(50,p.Resource);
            b.Team[0].Hp=0;
            Assert.False(b.Play(0,0));
        }
    }
}
