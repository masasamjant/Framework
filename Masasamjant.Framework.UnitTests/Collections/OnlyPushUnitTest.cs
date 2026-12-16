namespace Masasamjant.Collections
{
    [TestClass]
    public class OnlyPushUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new OnlyPush<int>(null!));
            var stack = new Stack<int>();
            var onlyPush = new OnlyPush<int>(stack);
            Assert.AreEqual(0, onlyPush.Count);
        }

        [TestMethod]
        public void Test_Push()
        {
            var stack = new Stack<int>();
            var onlyPush = new OnlyPush<int>(stack);
            onlyPush.Push(1);
            onlyPush.Push(2);
            Assert.AreEqual(2, onlyPush.Count);
            Assert.AreEqual(2, stack.Pop());
            Assert.AreEqual(1, stack.Pop());
            Assert.AreEqual(0, onlyPush.Count);
        }
    }
}
