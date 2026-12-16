using System.Diagnostics.CodeAnalysis;

namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents stack that only allows to pop elements from the stack. 
    /// Use this when need to expose stack to other components, but want to restrict them from adding elements to the stack.
    /// </summary>
    public sealed class OnlyPop<T> : IOnlyPop<T>
    {
        private readonly Stack<T> source;

        /// <summary>
        /// Initializes new instance of the <see cref="OnlyPop{T}"/> class.
        /// </summary>
        /// <param name="source">The source stack.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="source"/> is <c>null</c>.</exception>
        public OnlyPop(Stack<T> source)
        {
            this.source = source ?? throw new ArgumentNullException(nameof(source));
        }

        /// <summary>
        /// Gets the count of items in stack.
        /// </summary>
        public int Count => source.Count;

        /// <summary>
        /// Pop item from top of the stack.
        /// </summary>
        /// <returns>A top item.</returns>
        /// <exception cref="InvalidOperationException">If the stack is empty.</exception>
        public T Pop() => source.Pop();

        /// <summary>
        /// Tries to pop item from top of the stack.
        /// </summary>
        /// <param name="item">The item from top when returns <c>true</c>; otherwise, the default value of <typeparamref name="T"/>.</param>
        /// <returns><c>true</c> if an item was successfully popped; otherwise, <c>false</c>.</returns>
        public bool TryPop([MaybeNullWhen(false)] out T item) => source.TryPop(out item);
    }
}
