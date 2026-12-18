namespace Masasamjant.Repositories
{
    /// <summary>
    /// Represents exception thrown by repository when arithmetic overflow occurs.
    /// </summary>
    public class RepositoryArithmeticOverflowException : RepositoryException
    {
        /// <summary>
        /// Initializes new instance of the <see cref="RepositoryArithmeticOverflowException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        public RepositoryArithmeticOverflowException(string message) 
            : this(message, null)
        { }

        /// <summary>
        /// Initializes new instance of the <see cref="RepositoryArithmeticOverflowException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        /// <param name="innerException">The inner exception.</param>
        public RepositoryArithmeticOverflowException(string message, Exception? innerException) 
            : base(message, innerException)
        {
        }
    }
}
