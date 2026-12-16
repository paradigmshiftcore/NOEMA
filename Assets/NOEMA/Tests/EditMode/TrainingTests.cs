using System;
using System.IO;
using NOEMA.Dive;
using NUnit.Framework;

namespace NOEMA.Tests
{
    internal class TrainingTests
    {
        [Test]
        public void PreparationAllowsPracticeButRejectsSpending()
        {
            var e=new Expedition(42,false,0);
            e.Act("prepare");
            Assert.False(e.Act("build/0/train/1"));
            Assert.False(e.Act("build/0/zip/0"));
            Assert.False(e.Act("build/0/opt/0"));
            Assert.NotNull(e.CreatePractice());
            Assert.AreEqual(200,e.Data);
            e.Act("deploy");
            Assert.IsNull(e.CreatePractice());
            Assert.False(e.Act("build/0/train/0"));
        }

        [Test]
        public void PracticeUsesBuildWithoutCommittingBattle()
        {
            var e=WorkshopTests.ReachStation();
            Assert.True(e.Act("build/0/train/2"));
            var steps=e.Record.steps.Count;
            int hp=e.Hp[0],data=e.Data;
            var b=e.CreatePractice();
            Assert.True(b.Execute("cast/0/0"));
            Assert.True(b.Execute("cast/1/2"));
            Assert.AreEqual(900-257,b.Enemy);
            Assert.AreEqual(257,b.Team[0].DamageDealt);
            Assert.AreEqual(2,b.Team[0].CardsPlayed);
            while(!b.Over) b.Execute("end");
            Assert.AreEqual(hp,e.Hp[0]);
            Assert.AreEqual(data,e.Data);
            Assert.AreEqual(steps,e.Record.steps.Count);
            Assert.IsNull(e.Fight);
            Assert.AreEqual(900,e.CreatePractice().Enemy);
            Assert.True(e.Act("leave"));
            Assert.True(e.Act("5a"));
            Assert.AreEqual(5,e.Fight.Team[0].AttackBonus);
            Assert.AreEqual(0,e.Fight.Team[1].AttackBonus);
        }

        [Test]
        public void BudgetAndTrainingSurviveReload()
        {
            var e=WorkshopTests.ReachStation();
            int before=e.Data;
            Assert.False(e.Act("build/1/opt/0"));
            Assert.False(e.Act("build/0/train/3"));
            Assert.True(e.Act("build/0/train/0"));
            Assert.True(e.Act("build/0/train/1"));
            Assert.True(e.Act("build/0/opt/0"));
            Assert.True(e.Act("build/0/zip/0"));
            Assert.AreEqual(before-230,e.Data);
            var path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".save");
            try
            {
                var file=new SaveSlot(path);
                file.Write(e);
                var copy=file.Load(out string note);
                Assert.AreEqual("",note);
                Assert.AreEqual(e.Data,copy.Data);
                Assert.AreEqual(56,copy.Builds[0].Capacity);
                Assert.AreEqual(25,copy.Builds[0].Storage);
                Assert.AreEqual(88,copy.Builds[0].Power);
                Assert.AreEqual(96,copy.Builds[1].Power);
                Assert.AreEqual(5,copy.Chips[0].Watts);
                Assert.True(copy.Act("build/0/up/0"));
            }
            finally { File.Delete(path); }
        }

        [Test]
        public void CapsAndInsufficientDataAreAtomic()
        {
            var e=WorkshopTests.ReachStation();
            for(int i=0;i<3;i++) Assert.True(e.Act("build/0/opt/0"));
            Assert.AreEqual(1,e.Chips[0].Watts);
            Assert.False(e.Act("build/0/opt/0"));
            for(int i=0;i<2;i++) Assert.True(e.Act("build/0/zip/0"));
            Assert.False(e.Act("build/0/zip/0"));
            for(int i=0;i<3;i++) Assert.True(e.Act("build/0/train/2"));
            Assert.False(e.Act("build/0/train/2"));
            Assert.True(e.Act("build/0/train/0"));
            int left=e.Data;
            Assert.False(e.Act("build/0/train/1"));
            Assert.AreEqual(left,e.Data);
            Assert.AreEqual(60,e.Builds[0].BasePower);
        }
    }
}

