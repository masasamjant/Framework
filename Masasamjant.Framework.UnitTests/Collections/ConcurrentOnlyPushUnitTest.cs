using System.Collections.Concurrent;

namespace Masasamjant.Collections
{
    [TestClass]
    public class ConcurrentOnlyPushUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new ConcurrentOnlyPush<int>(null!));
            var stack = new ConcurrentStack<int>();
            var onlyPush = new ConcurrentOnlyPush<int>(stack);
            Assert.AreEqual(0, onlyPush.Count);
        }

        [TestMethod]
        public void Test_Push()
        {
            var stack = new ConcurrentStack<int>();
            var onlyPush = new ConcurrentOnlyPush<int>(stack);
            onlyPush.Push(1);
            onlyPush.Push(2);
            Assert.AreEqual(2, onlyPush.Count);
            Assert.AreEqual(2, stack.TryPop(out var result) ? result : throw new InvalidOperationException());
            Assert.AreEqual(1, stack.TryPop(out result) ? result : throw new InvalidOperationException());
            Assert.AreEqual(0, onlyPush.Count);
        }
    }
}
