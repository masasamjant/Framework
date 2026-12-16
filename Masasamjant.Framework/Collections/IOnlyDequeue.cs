using System.Diagnostics.CodeAnalysis;

namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents queue that only allows to dequeue elements from the queue.
    /// </summary>
    public interface IOnlyDequeue<T>
    {
        /// <summary>
        /// Gets the count of items in queue.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Dequeue item from queue.
        /// </summary>
        /// <returns>A dequeued item.</returns>
        /// <exception cref="InvalidOperationException">If the queue is empty.</exception>
        T Dequeue();

        /// <summary>
        /// Tries to dequeue item from queue.
        /// </summary>
        /// <param name="item">The dequeued item, if returns <c>true</c>.</param>
        /// <returns><c>true</c> if an item was dequeued; otherwise, <c>false</c>.</returns>
        bool TryDequeue([MaybeNullWhen(false)] out T item);
    }
}
