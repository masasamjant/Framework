using System.Diagnostics.CodeAnalysis;

namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents queue that only allows to dequeue elements from the queue. 
    /// Use this when need to expose queue to other components, but want to restrict them from adding elements to the queue.
    /// </summary>
    public sealed class OnlyDequeue<T> : IOnlyDequeue<T>
    {
        private readonly Queue<T> source;

        /// <summary>
        /// Initializes new instance of the <see cref="OnlyDequeue{T}"/> class.
        /// </summary>
        /// <param name="source">The source queue.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="source"/> is <c>null</c>.</exception>
        public OnlyDequeue(Queue<T> source)
        {
            this.source = source ?? throw new ArgumentNullException(nameof(source));
        }

        /// <summary>
        /// Gets the count of items in queue.
        /// </summary>
        public int Count => source.Count;

        /// <summary>
        /// Dequeue item from queue.
        /// </summary>
        /// <returns>A dequeued item.</returns>
        /// <exception cref="InvalidOperationException">If the queue is empty.</exception>
        public T Dequeue() => source.Dequeue();

        /// <summary>
        /// Tries to dequeue item from queue.
        /// </summary>
        /// <param name="item">The dequeued item, if returns <c>true</c>.</param>
        /// <returns><c>true</c> if an item was dequeued; otherwise, <c>false</c>.</returns>
        public bool TryDequeue([MaybeNullWhen(false)] out T item) 
            => source.TryDequeue(out item);
    }
}
