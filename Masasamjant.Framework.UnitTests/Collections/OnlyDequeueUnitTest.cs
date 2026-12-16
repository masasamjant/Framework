namespace Masasamjant.Collections
{
    [TestClass]
    public class OnlyDequeueUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new OnlyDequeue<int>(null!));
            var queue = new Queue<int>();
            var onlyDequeue = new OnlyDequeue<int>(queue);
            Assert.AreEqual(0, onlyDequeue.Count);
        }

        [TestMethod]
        public void Test_Dequeue()
        {
            var queue = new Queue<int>();
            var onlyDequeue = new OnlyDequeue<int>(queue);
            Assert.ThrowsException<InvalidOperationException>(() => onlyDequeue.Dequeue());
            queue.Enqueue(1);
            queue.Enqueue(2);
            Assert.AreEqual(2, onlyDequeue.Count);
            Assert.AreEqual(1, onlyDequeue.Dequeue());
            Assert.AreEqual(2, onlyDequeue.Dequeue());
            Assert.AreEqual(0, onlyDequeue.Count);
            Assert.AreEqual(0, queue.Count);
        }

        [TestMethod]
        public void Test_TryDequeue()
        {
            var queue = new Queue<int>();
            var onlyDequeue = new OnlyDequeue<int>(queue);
            Assert.IsFalse(onlyDequeue.TryDequeue(out var item));
            queue.Enqueue(1);
            Assert.AreEqual(1, onlyDequeue.Count);
            Assert.IsTrue(onlyDequeue.TryDequeue(out item));
            Assert.AreEqual(1, item);
            Assert.AreEqual(0, onlyDequeue.Count);
            Assert.AreEqual(0, queue.Count);
        }
    }
}
