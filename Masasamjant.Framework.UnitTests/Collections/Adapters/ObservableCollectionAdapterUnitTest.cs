namespace Masasamjant.Collections.Adapters
{
    [TestClass]
    public class ObservableCollectionAdapterUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            var collection = new List<int>() { 1 };
            var adapter = new ObservableCollectionAdapter<int>(collection);
            Assert.IsNotNull(adapter);
            Assert.IsTrue(adapter.Contains(1));
        }

        [TestMethod]
        public void Test_AddObserver()
        {
            var collection = new List<int>() { 1 };
            var adapter = new ObservableCollectionAdapter<int>(collection);
            var observer = new CollectionObserver();
            adapter.AddObserver(observer);
            Assert.AreEqual(1, adapter.ObserversCount);
            Assert.ThrowsException<ArgumentNullException>(() => adapter.AddObserver(null!));
        }

        [TestMethod]
        public void Test_RemoveObserver()
        {
            var collection = new List<int>() { 1 };
            var adapter = new ObservableCollectionAdapter<int>(collection);
            var observer = new CollectionObserver();
            adapter.AddObserver(observer);
            Assert.AreEqual(1, adapter.ObserversCount);
            Assert.IsTrue(adapter.RemoveObserver(observer));
            Assert.AreEqual(0, adapter.ObserversCount);
            Assert.IsFalse(adapter.RemoveObserver(observer));
            Assert.ThrowsException<ArgumentNullException>(() => adapter.RemoveObserver(null!));
        }

        [TestMethod]
        public void Test_RemoveObservers()
        {
            var collection = new List<int>() { 1 };
            var adapter = new ObservableCollectionAdapter<int>(collection);
            adapter.AddObserver(new CollectionObserver());
            adapter.AddObserver(new CollectionObserver());
            Assert.AreEqual(2, adapter.ObserversCount);
            adapter.RemoveObservers();
            Assert.AreEqual(0, adapter.ObserversCount);
        }

        [TestMethod]
        public void Test_Observing()
        {
            var observer1 = new CollectionObserver();
            var observer2 = new CollectionObserver();
            var collection = new List<int>();
            var adapter = new ObservableCollectionAdapter<int>(collection);
            adapter.AddObserver(observer1);
            adapter.AddObserver(observer2);
            
            adapter.Add(1);
            Assert.IsTrue(observer1.Contains(1));
            Assert.IsTrue(observer2.Contains(1));
            
            adapter.Clear();
            Assert.IsFalse(observer1.Contains(1));
            Assert.IsFalse(observer2.Contains(1));
            
            adapter.Add(2);
            adapter.Add(3);
            Assert.IsTrue(observer1.Contains(2));
            Assert.IsTrue(observer1.Contains(3));
            Assert.IsTrue(observer2.Contains(2));
            Assert.IsTrue(observer2.Contains(3));

            adapter.Remove(2);
            Assert.IsFalse(observer1.Contains(2));
            Assert.IsTrue(observer1.Contains(3));
            Assert.IsFalse(observer2.Contains(2));
            Assert.IsTrue(observer2.Contains(3));

            adapter.Add(4);

            bool first = true;
            foreach (var item in adapter)
            {
                if (first)
                {
                    first = false;
                    Assert.IsTrue(observer1.IsEnumerating);
                    Assert.IsTrue(observer2.IsEnumerating);
                }
            }

            Assert.IsFalse(observer1.IsEnumerating);
            Assert.IsFalse(observer2.IsEnumerating);
        }

        private sealed class CollectionObserver : ICollectionObserver<int>
        {
            private readonly List<int> items = new List<int>();

            public void Added(int item)
            {
                items.Add(item);
            }

            public void Cleared()
            {
                items.Clear();
            }

            public bool IsEnumerating { get; private set; }

            public void Enumerated()
            {
                IsEnumerating = false;
            }

            public void Enumerating()
            {
                IsEnumerating = true;
            }

            public void Removed(int item)
            {
                items.Remove(item);
            }

            public bool Contains(int item)
            {
                return items.Contains(item);
            }
        }
    }
}
