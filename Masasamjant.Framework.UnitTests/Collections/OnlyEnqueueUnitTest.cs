namespace Masasamjant.Collections
{
    [TestClass]
    public class OnlyEnqueueUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new OnlyEnqueue<int>(null!));
            var queue = new Queue<int>();
            var onlyEnqueue = new OnlyEnqueue<int>(queue);
            Assert.AreEqual(0, onlyEnqueue.Count);
        }

        [TestMethod]
        public void Test_Enqueue()
        {
            var queue = new Queue<int>();
            var onlyEnqueue = new OnlyEnqueue<int>(queue);
            onlyEnqueue.Enqueue(1);
            onlyEnqueue.Enqueue(2);
            onlyEnqueue.Enqueue(3);
            Assert.AreEqual(3, onlyEnqueue.Count);
            Assert.AreEqual(1, queue.Dequeue());
            Assert.AreEqual(2, queue.Dequeue());
            Assert.AreEqual(3, queue.Dequeue());
            Assert.AreEqual(0, onlyEnqueue.Count);
        }
    }
}
