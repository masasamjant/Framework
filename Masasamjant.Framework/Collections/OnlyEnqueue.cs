namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents queue that only allows to enqueue elements to the queue. 
    /// Use this when need to expose queue to other components, but want to restrict them from removing elements from the queue.
    /// </summary>
    public sealed class OnlyEnqueue<T> : IOnlyEnqueue<T>
    {
        private readonly Queue<T> source;

        /// <summary>
        /// Initializes new instance of the <see cref="OnlyEnqueue{T}"/> class.
        /// </summary>
        /// <param name="source">The source queue.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="source"/> is <c>null</c>.</exception>
        public OnlyEnqueue(Queue<T> source)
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
