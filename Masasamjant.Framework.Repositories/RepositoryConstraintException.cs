namespace Masasamjant.Repositories
{
    /// <summary>
    /// Represents exception thrown by repository when constraint is violated.
    /// </summary>
    public sealed class RepositoryConstraintException : RepositoryException
    {
        /// <summary>
        /// Initializes new instance of the <see cref="RepositoryConstraintException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        /// <param name="constraintName">The name of the violated constraint.</param>
        public RepositoryConstraintException(string message, string? constraintName)
            : this(message, constraintName, null)
        { }

        /// <summary>
        /// Initializes new instance of the <see cref="RepositoryConstraintException"/> class.
        /// </summary>
        /// <param name="message">The exception message.</param>
        /// <param name="constraintName">The name of the violated constraint.</param>
        /// <param name="innerException">The inner exception.</param>
        public RepositoryConstraintException(string message, string? constraintName, Exception? innerException)
            : base(message, innerException)
        {
            ConstraintName = constraintName;
        }

        /// <summary>
        /// Gets the name of violated constraint, if available.
        /// </summary>
        public string? ConstraintName { get; }
    }
}
