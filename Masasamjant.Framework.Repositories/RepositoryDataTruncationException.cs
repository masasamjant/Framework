namespace Masasamjant.Repositories
{
    /// <summary>
    /// Represents exception thrown by repository when operation would truncate data.
    /// </summary>
    public sealed class RepositoryDataTruncationException : RepositoryException
    {
        /// <summary>
        /// Initializes new instance of the <see cref="RepositoryDataTruncationException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        public RepositoryDataTruncationException(string message)
            : this(message, null)
        { }

        /// <summary>
        /// Initializes new instance of the <see cref="RepositoryDataTruncationException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        /// <param name="innerException">The inner exception or <c>null</c>.</param>
        public RepositoryDataTruncationException(string message, Exception? innerException) 
            : base(message, innerException)
        {
        }
    }
}