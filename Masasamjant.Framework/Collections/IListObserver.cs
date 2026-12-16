namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents observer of <see cref="IObservableList{T}"/> list.
    /// </summary>
    /// <typeparam name="T">The type of the list item.</typeparam>
    public interface IListObserver<T> : ICollectionObserver<T>
    {
        /// <summary>
        /// Invoked when item is inserted at specified index.
        /// </summary>
        /// <param name="index">The index at which the item was inserted.</param>
        /// <param name="item">The inserted item.</param>
        void Inserted(int index, T item);

        /// <summary>
        /// Invoked when item is removed at specified index.
        /// </summary>
        /// <param name="index">The index at which the item was removed.</param>
        /// <param name="item">The removed item.</param>
        void RemovedAt(int index, T item);

        /// <summary>
        /// Invoked when item is replaced at specified index.
        /// </summary>
        /// <param name="index">The index at which the item was replaced.</param>
        /// <param name="oldItem">The old item.</param>
        /// <param name="newItem">The new item.</param>
        void Replaced(int index, T oldItem, T newItem);
    }
}
