using System.Collections.Concurrent;

namespace Masasamjant.Collections
{
    [TestClass]
    public class ConcurrentOnlyEnqueueUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new ConcurrentOnlyEnqueue<int>(null!));
            var queue = new ConcurrentQueue<int>();
            var onlyEnqueue = new ConcurrentOnlyEnqueue<int>(queue);
            Assert.AreEqual(0, onlyEnqueue.Count);
        }

        [TestMethod]
        public void Test_Enqueue()
        {
            var queue = new ConcurrentQueue<int>();
            var onlyEnqueue = new ConcurrentOnlyEnqueue<int>(queue);
            onlyEnqueue.Enqueue(1);
            onlyEnqueue.Enqueue(2);
            onlyEnqueue.Enqueue(3);
            Assert.AreEqual(3, onlyEnqueue.Count);
            Assert.AreEqual(1, queue.TryDequeue(out var result1) ? result1 : throw new InvalidOperationException());
            Assert.AreEqual(2, queue.TryDequeue(out var result2) ? result2 : throw new InvalidOperationException());
            Assert.AreEqual(3, queue.TryDequeue(out var result3) ? result3 : throw new InvalidOperationException());
            Assert.AreEqual(0, onlyEnqueue.Count);
        }
    }
}
