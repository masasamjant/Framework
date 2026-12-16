namespace Masasamjant.Collections.Adapters
{
    /// <summary>
    /// <see cref="ListAdapter{T}"/> that implements <see cref="IObservableList{T}"/> interface.
    /// </summary>
    /// <typeparam name="T">The type of the list item.</typeparam>
    public sealed class ObservableListAdapter<T> : ListAdapter<T>, IObservableList<T>, IObservableCollection<T>
    {
        private readonly List<IListObserver<T>> observers = new List<IListObserver<T>>();

        /// <summary>
        /// Initializes new instance of the <see cref="ObservableListAdapter{T}"/> class.
        /// </summary>
        /// <param name="list">The list to adapt.</param>
        public ObservableListAdapter(IList<T> list)
            : base(list)
        { }

        /// <summary>
        /// Gets how many observers are associated with collection.
        /// </summary>
        public int ObserversCount => observers.Count;

        /// <summary>
        /// Gets or sets the item at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the item to get or set.</param>
        /// <returns>The item at the specified index.</returns>
        public override T this[int index] 
        { 
            get => base[index];
            set 
            {
                var item = base[index];
                base[index] = value;
                OnReplaced(index, item, value);
            }
        }

        /// <summary>
        /// Adds an item to the list.
        /// </summary>
        /// <param name="item">The item to add.</param>
        public override void Add(T item)
        {
            base.Add(item);
            OnAdded(item);
        }

        /// <summary>
        /// Clears the list.
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            OnCleared();
        }

        /// <summary>
        /// Gets an enumerator that iterates through the list.
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the list.</returns>
        public override IEnumerator<T> GetEnumerator()
        {
            foreach (var observer in observers)
                observer.Enumerating();

            var enumerator = base.GetEnumerator();

            while (enumerator.MoveNext())
                yield return enumerator.Current;

            foreach (var observer in observers)
                observer.Enumerated();
        }

        /// <summary>
        /// Inserts an item at the specified index in the list.
        /// </summary>
        /// <param name="index">The zero-based index at which the item should be inserted.</param>
        /// <param name="item">The item to insert.</param>
        public override void Insert(int index, T item)
        {
            base.Insert(index, item);
            OnInserted(index, item);
        }

        /// <summary>
        /// Removes the first occurrence of a specific object from the list.
        /// </summary>
        /// <param name="item">The item to remove from the list.</param>
        /// <returns><c>true</c> if the item was successfully removed; otherwise, <c>false</c>.</returns>
        public override bool Remove(T item)
        {
            if (base.Remove(item))
            {
                OnRemoved(item);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Removes the item at the specified index from the list.
        /// </summary>
        /// <param name="index">The zero-based index of the item to remove.</param>
        public override void RemoveAt(int index)
        {
            var item = this[index];
            base.RemoveAt(index);
            OnRemovedAt(index, item);
        }

        /// <summary>
        /// Add specified observer to observe the collection.
        /// </summary>
        /// <param name="observer">The collection observer.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="observer"/> is <c>null</c>.</exception>
        public void AddObserver(IListObserver<T> observer)
        {
            ArgumentNullException.ThrowIfNull(observer);
            
            if (observers.Count == 0)
                observers.Add(observer);
            else
            {
                if (!observers.Contains(observer))
                    observers.Add(observer);
            }
        }

        /// <summary>
        /// Remove specified observer.
        /// </summary>
        /// <param name="observer">The collection observer to remove.</param>
        /// <returns><c>true</c> if contained observer; otherwise, <c>false</c>.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="observer"/> is <c>null</c>.</exception>
        public bool RemoveObserver(IListObserver<T> observer)
        {
            ArgumentNullException.ThrowIfNull(observer);
            return observers.Remove(observer);
        }

        /// <summary>
        /// Remove all observers.
        /// </summary>
        public void RemoveObservers()
        {
            observers.Clear();
        }

        private void OnAdded(T item)
        {
            foreach (var observer in observers)
                observer.Added(item);
        }

        private void OnCleared()
        {
            foreach (var observer in observers)
                observer.Cleared();
        }

        private void OnRemoved(T item)
        {
            foreach (var observer in observers)
                observer.Removed(item);
        }

        private void OnRemovedAt(int index, T item)
        {
            foreach (var observer in observers)
                observer.RemovedAt(index, item);
        }

        private void OnInserted(int index, T item)
        {
            foreach (var observer in observers)
                observer.Inserted(index, item);
        }

        private void OnReplaced(int index, T oldItem, T newItem)
        {
            foreach (var observer in observers)
                observer.Replaced(index, oldItem, newItem);
        }

        void IObservableCollection<T>.AddObserver(ICollectionObserver<T> observer)
        {
            if (observer is IListObserver<T> listObserver)
                AddObserver(listObserver);
        }

        bool IObservableCollection<T>.RemoveObserver(ICollectionObserver<T> observer)
        {
            if (observer is IListObserver<T> listObserver)
                return RemoveObserver(listObserver);
            return false;
        }
    }
}
