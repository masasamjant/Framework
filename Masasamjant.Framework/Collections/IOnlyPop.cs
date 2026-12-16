using System.Diagnostics.CodeAnalysis;

namespace Masasamjant.Collections
{
    /// <summary>
    /// Represents stack that only allows to pop elements from the stack.
    /// </summary>
    public interface IOnlyPop<T>
    {
        /// <summary>
        /// Gets the count of items in stack.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Pop item from top of the stack.
        /// </summary>
        /// <returns>A top item.</returns>
        /// <exception cref="InvalidOperationException">If the stack is empty.</exception>
        T Pop();

        /// <summary>
        /// Tries to pop item from top of the stack.
        /// </summary>
        /// <param name="item">The item from top when returns <c>true</c>; otherwise, the default value of <typeparamref name="T"/>.</param>
        /// <returns><c>true</c> if an item was successfully popped; otherwise, <c>false</c>.</returns>
        bool TryPop([MaybeNullWhen(false)] out T item);
    }
}
