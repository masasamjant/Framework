namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents queue that only allows to enqueue elements to the queue.
    /// </summary>
    public interface IOnlyEnqueue<T>
    {
        /// <summary>
        /// Gets the count of items in queue.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Enqueue specified item.
        /// </summary>
        /// <param name="item">The item to enqueue.</param>
        void Enqueue(T item);
    }
}
