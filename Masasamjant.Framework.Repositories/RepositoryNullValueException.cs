namespace Masasamjant.Repositories
{
    /// <summary>
    /// Represents exception thrown by repository when attempt to use null value when null value is not allowed.
    /// </summary>
    public sealed class RepositoryNullValueException : RepositoryException
    {
        /// <summary>
        /// Initializes new instance of the <see cref="RepositoryNullValueException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        public RepositoryNullValueException(string message)
            : this(message, null)
        { }

        /// <summary>
        /// Initializes new instance of the <see cref="RepositoryNullValueException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        /// <param name="innerException">The inner exception or <c>null</c>.</param>
        public RepositoryNullValueException(string message, Exception? innerException) 
            : base(message, innerException)
        {
        }
    }
}