namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents list that can be observed using <see cref="IListObserver{T}"/>.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IObservableList<T> : IList<T>, IObservableCollection<T>
    {
        /// <summary>
        /// Add specified observer to observe the collection.
        /// </summary>
        /// <param name="observer">The collection observer.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="observer"/> is <c>null</c>.</exception>
        void AddObserver(IListObserver<T> observer);

        /// <summary>
        /// Remove specified observer.
        /// </summary>
        /// <param name="observer">The collection observer to remove.</param>
        /// <returns><c>true</c> if contained observer; otherwise, <c>false</c>.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="observer"/> is <c>null</c>.</exception>
        bool RemoveObserver(IListObserver<T> observer);
    }
}
