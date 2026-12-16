namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents observer of <see cref="IObservableCollection{T}"/> collection.
    /// </summary>
    /// <typeparam name="T">The type of the collection item.</typeparam>
    public interface ICollectionObserver<T>
    {
        /// <summary>
        /// Invoked when item is added.
        /// </summary>
        /// <param name="item">The added item.</param>
        void Added(T item);

        /// <summary>
        /// Invoked when item was removed.
        /// </summary>
        /// <param name="item">The removed item.</param>
        void Removed(T item);

        /// <summary>
        /// Invoked when collection is cleared.
        /// </summary>
        void Cleared();

        /// <summary>
        /// Invoked when enumerating collection begin.
        /// </summary>
        void Enumerating();

        /// <summary>
        /// Invoked when enumerating collection end.
        /// </summary>
        void Enumerated();
    }
}
