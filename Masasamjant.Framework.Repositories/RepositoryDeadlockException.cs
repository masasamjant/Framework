namespace Masasamjant.Repositories
{
    /// <summary>
    /// Represents exception thrown when a repository operation encounters a deadlock.
    /// With databases, a deadlock occurs when two or more transactions are waiting for each other to release locks, resulting in a situation where none of the transactions can proceed. 
    /// This exception indicates that such a deadlock has been detected during a repository operation.
    /// </summary>
    public sealed class RepositoryDeadlockException : RepositoryException
    {
        /// <summary>
        /// Initializes new instance of the <see cref="RepositoryDeadlockException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        public RepositoryDeadlockException(string message) 
            : this(message, null)
        {
        }

        /// <summary>
        /// Initializes new instance of the <see cref="RepositoryDeadlockException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        /// <param name="innerException">The inner exception.</param>
        public RepositoryDeadlockException(string message, Exception? innerException) 
            : base(message, innerException)
        { }
    }
}
