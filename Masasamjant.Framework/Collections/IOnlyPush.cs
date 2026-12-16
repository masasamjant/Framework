namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents stack that only allows to push elements to the stack.
    /// </summary>
    public interface IOnlyPush<T>
    {
        /// <summary>
        /// Gets the count of items in stack.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Push item to top of the stack.
        /// </summary>
        /// <param name="item">The item to push.</param>
        void Push(T item);
    }
}
