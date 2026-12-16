using System.Collections.Concurrent;

namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents concurrent queue that only allows to enqueue elements to the queue. 
    /// Use this when need to expose concurrent queue to other components, but want to restrict them from removing elements from the queue.
    /// </summary>
    public sealed class ConcurrentOnlyEnqueue<T> : IOnlyEnqueue<T>
    {
        private readonly ConcurrentQueue<T> source;

        /// <summary>
        /// Initializes new instance of the <see cref="ConcurrentOnlyEnqueue{T}"/> class.
        /// </summary>
        /// <param name="source">The source queue.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="source"/> is <c>null</c>.</exception>
        public ConcurrentOnlyEnqueue(ConcurrentQueue<T> source)
        {
            this.source = source ?? throw new ArgumentNullException(nameof(source));
        }

        /// <summary>
        /// Gets the count of items in queue.
        /// </summary>
        public int Count => source.Count;

        /// <summary>
        /// Enqueue specified item.
        /// </summary>
        /// <param name="item">The item to enqueue.</param>
        public void Enqueue(T item)
        {
            source.Enqueue(item);
        }
    }
}
