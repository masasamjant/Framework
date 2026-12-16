namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents collection that can be observed using <see cref="ICollectionObserver{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of the collection item.</typeparam>
    public interface IObservableCollection<T> : ICollection<T>
    {
        /// <summary>
        /// Gets how many observers are associated with collection.
        /// </summary>
        int ObserversCount { get; }

        /// <summary>
        /// Add specified observer to observe the collection.
        /// </summary>
        /// <param name="observer">The collection observer.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="observer"/> is <c>null</c>.</exception>
        void AddObserver(ICollectionObserver<T> observer);

        /// <summary>
        /// Remove specified observer.
        /// </summary>
        /// <param name="observer">The collection observer to remove.</param>
        /// <returns><c>true</c> if contained observer; otherwise, <c>false</c>.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="observer"/> is <c>null</c>.</exception>
        bool RemoveObserver(ICollectionObserver<T> observer);

        /// <summary>
        /// Remove all observers.
        /// </summary>
        void RemoveObservers();
    }
}
