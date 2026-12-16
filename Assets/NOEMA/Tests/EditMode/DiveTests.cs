using NOEMA.Dive;
using NUnit.Framework;
using System.Linq;

namespace NOEMA.Tests
{
    internal class DiveTests
    {
        [Test]
        public void FixedRoute()
        {
            var domain = new DomainDefinition(0,false);
            CollectionAssert.AreEqual(new[]{Kind.Conflict,Kind.Event,Kind.Repair,Kind.Risk,Kind.Rebuild,Kind.Conflict,Kind.Boss},
                domain.Nodes.Select(n=>n.Type));
            Walk(domain,"0a",new string[0]);
        }

        static void Walk(DomainDefinition d,string id,string[] path)
        {
            Assert.Less(path.Length,7);
            var run = new RunState(d,"REI-07");
            var route = path.Append(id).ToArray();
            foreach (var step in route)
            {
                Assert.IsTrue(run.Enter(step));
                Assert.IsFalse(run.Enter(step));
                Assert.IsFalse(run.Resolve("invalid",true));
                Assert.IsTrue(run.Resolve(step,true));
                Assert.IsFalse(run.Resolve(step,false));
            }
            if (run.Current.Type==Kind.Boss)
            {
                Assert.AreEqual(Phase.Victory,run.Status);
                Assert.AreEqual(7,run.Cleared.Count);
                Assert.IsEmpty(run.Current.Next);
                return;
            }
            Assert.IsNotEmpty(run.Current.Next);
            foreach (var next in run.Current.Next) Walk(d,next,route);
        }

        [Test]
        public void AllBranchesReachBoss()
        {
            for (uint i=0;i<32;i++)
            {
                var d = new DomainDefinition(i,true);
                var repeat = new DomainDefinition(i,true);
                CollectionAssert.AreEqual(d.Nodes.Select(n=>n.Type),repeat.Nodes.Select(n=>n.Type));
                Walk(d,"0a",new string[0]);
            }
        }

        [Test]
        public void LossAndRestart()
        {
            var d = new DomainDefinition(42,true);
            Assert.Throws<System.ArgumentException>(()=>new RunState(d,"unknown"));
            var run = new RunState(d,"AEGIS-01");
            Assert.IsFalse(run.Enter("6a"));
            Assert.IsTrue(run.Enter("0a"));
            Assert.IsTrue(run.Resolve("0a",false));
            Assert.IsFalse(run.Enter("1a"));
            Assert.AreEqual(Phase.Defeat,run.Status);
            var next = new RunState(d,"REI-07");
            Assert.AreNotEqual(run.RunId,next.RunId);
            Assert.IsTrue(next.Enter("0a"));
        }
    }
}
