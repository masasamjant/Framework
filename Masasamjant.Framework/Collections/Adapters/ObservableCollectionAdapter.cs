namespace Masasamjant.Collections.Adapters
{
    /// <summary>
    /// <see cref="CollectionAdapter{T}"/> that implements <see cref="IObservableCollection{T}"/> interface.
    /// </summary>
    /// <typeparam name="T">The type of the collection item.</typeparam>
    public sealed class ObservableCollectionAdapter<T> : CollectionAdapter<T>, IObservableCollection<T>
    {
        private readonly List<ICollectionObserver<T>> observers = new List<ICollectionObserver<T>>();

        /// <summary>
        /// Initializes new instance of the <see cref="ObservableCollectionAdapter{T}"/> class.
        /// </summary>
        /// <param name="collection">The collection to adapt.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="collection"/> is <c>null</c>.</exception>
        public ObservableCollectionAdapter(ICollection<T> collection) 
            : base(collection)
        { }

        /// <summary>
        /// Gets how many observers are associated with collection.
        /// </summary>
        public int ObserversCount => observers.Count;

        /// <summary>
        /// Adds an item to the collection.
        /// </summary>
        /// <param name="item">The item to add.</param>
        public override void Add(T item)
        {
            base.Add(item);
            OnAdded(item);
        }

        /// <summary>
        /// Clears the collection.
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            OnCleared();
        }

        /// <summary>
        /// Gets an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the collection.</returns>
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
        /// Removes the first occurrence of a specific object from the collection.
        /// </summary>
        /// <param name="item">The item to remove from the collection.</param>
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
        /// Add specified observer to observe the collection.
        /// </summary>
        /// <param name="observer">The collection observer.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="observer"/> is <c>null</c>.</exception>
        public void AddObserver(ICollectionObserver<T> observer)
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
        public bool RemoveObserver(ICollectionObserver<T> observer)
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
    }
}
