using NOEMA.Core;
using NUnit.Framework;

namespace NOEMA.Tests
{
    internal class StreamTests
    {
        [Test] public void KnownSequence()
        {
            var stream = new SeedStream(42);
            foreach (int n in new[]{24,56,31,17,59,85,67,22})
                Assert.AreEqual(n,stream.Next(100));
        }

        [TestCase(0u)]
        [TestCase(uint.MaxValue)]
        public void ReplayAndResume(uint seed)
        {
            var a = new SeedStream(seed);
            var b = new SeedStream(seed);
            for (int i=0;i<128;i++) Assert.AreEqual(a.Next(97),b.Next(97));
            var restored = new SeedStream(a.State);
            Assert.AreEqual(a.Next(int.MaxValue),restored.Next(int.MaxValue));
            Assert.AreEqual(0,a.Next(1));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void InvalidBoundDoesNotConsume(int limit)
        {
            var a = new SeedStream(42);
            Assert.Throws<System.ArgumentOutOfRangeException>(()=>a.Next(limit));
            Assert.AreEqual(42u,a.State);
        }
    }
}
