using System.Collections.Concurrent;

namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents concurrent stack that only allows to push elements to the stack. 
    /// Use this when need to expose concurrent stack to other components, but want to restrict them from removing elements from the stack.
    /// </summary>
    public sealed class ConcurrentOnlyPush<T> : IOnlyPush<T>
    {
        private readonly ConcurrentStack<T> source;

        /// <summary>
        /// Initializes new instance of the <see cref="ConcurrentOnlyPush{T}"/> class.
        /// </summary>
        /// <param name="source">The source stack.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="source"/> is <c>null</c>.</exception>
        public ConcurrentOnlyPush(ConcurrentStack<T> source)
        {
            this.source = source ?? throw new ArgumentNullException(nameof(source));
        }

        /// <summary>
        /// Gets the count of items in stack.
        /// </summary>
        public int Count => source.Count;

        /// <summary>
        /// Push item to top of the stack.
        /// </summary>
        /// <param name="item">The item to push.</param>
        public void Push(T item) => source.Push(item);
    }
}
