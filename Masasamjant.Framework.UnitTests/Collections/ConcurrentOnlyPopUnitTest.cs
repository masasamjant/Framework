using System.Collections.Concurrent;

namespace Masasamjant.Collections
{
    [TestClass]
    public class ConcurrentOnlyPopUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new ConcurrentOnlyPop<int>(null!));
            var stack = new ConcurrentStack<int>();
            var onlyPop = new ConcurrentOnlyPop<int>(stack);
            Assert.AreEqual(0, onlyPop.Count);
        }

        [TestMethod]
        public void Test_Pop()
        {
            var stack = new ConcurrentStack<int>();
            var onlyPop = new ConcurrentOnlyPop<int>(stack);
            Assert.ThrowsException<InvalidOperationException>(() => onlyPop.Pop());
            stack.Push(1);
            stack.Push(2);
            Assert.AreEqual(2, onlyPop.Count);
            Assert.AreEqual(2, onlyPop.Pop());
            Assert.AreEqual(1, onlyPop.Pop());
            Assert.AreEqual(0, onlyPop.Count);
        }

        [TestMethod]
        public void Test_TryPop()
        {
            var stack = new ConcurrentStack<int>();
            var onlyPop = new ConcurrentOnlyPop<int>(stack);
            Assert.IsFalse(onlyPop.TryPop(out var item));
            stack.Push(2);
            Assert.AreEqual(1, onlyPop.Count);
            Assert.IsTrue(onlyPop.TryPop(out item));
            Assert.AreEqual(2, item);
            Assert.IsFalse(onlyPop.TryPop(out item));
            Assert.AreEqual(0, onlyPop.Count);
        }
    }
}
