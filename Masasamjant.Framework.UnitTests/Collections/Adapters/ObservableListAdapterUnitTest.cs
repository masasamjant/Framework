namespace Masasamjant.Collections.Adapters
{
    [TestClass]
    public class ObservableListAdapterUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            var list = new List<int>() { 1 };
            var adapter = new ObservableListAdapter<int>(list);
            Assert.IsNotNull(adapter);
            Assert.IsTrue(adapter.Contains(1));
        }

        [TestMethod]
        public void Test_AddObserver()
        {
            var list = new List<int>() { 1 };
            var adapter = new ObservableListAdapter<int>(list);
            var observer = new ListObserver();
            adapter.AddObserver(observer);
            Assert.AreEqual(1, adapter.ObserversCount);
            Assert.ThrowsException<ArgumentNullException>(() => adapter.AddObserver(null!));
        }

        [TestMethod]
        public void Test_RemoveObserver()
        {
            var list = new List<int>() { 1 };
            var adapter = new ObservableListAdapter<int>(list);
            var observer = new ListObserver();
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
            var list = new List<int>() { 1 };
            var adapter = new ObservableListAdapter<int>(list);
            adapter.AddObserver(new ListObserver());
            adapter.AddObserver(new ListObserver());
            Assert.AreEqual(2, adapter.ObserversCount);
            adapter.RemoveObservers();
            Assert.AreEqual(0, adapter.ObserversCount);
        }

        [TestMethod]
        public void Test_Observing()
        {
            var observer1 = new ListObserver();
            var observer2 = new ListObserver();
            var collection = new List<int>();
            var adapter = new ObservableListAdapter<int>(collection);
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

            adapter.RemoveAt(0);
            Assert.IsFalse(observer1.Contains(3));
            Assert.IsFalse(observer2.Contains(3));

            adapter.Insert(0, 5);
            Assert.IsTrue(observer1.Contains(5));
            Assert.IsTrue(observer2.Contains(5));

            adapter[0] = 6;
            Assert.IsFalse(observer1.Contains(5));
            Assert.IsFalse(observer2.Contains(5));
            Assert.IsTrue(observer1.Contains(6));
            Assert.IsTrue(observer2.Contains(6));
        }

        private sealed class ListObserver : IListObserver<int>, ICollectionObserver<int>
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

            public void Inserted(int index, int item)
            {
                items.Insert(index, item);
            }

            public void RemovedAt(int index, int item)
            {
                items.RemoveAt(index);
            }

            public void Replaced(int index, int oldItem, int newItem)
            {
                items[index] = newItem;
            }
        }
    }
}
