using Masasamjant.Repositories.Abstractions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Masasamjant.Repositories.EntityFramework
{
    /// <summary>
    /// Represents abstract repository context using Entity Framework with SQL Server.
    /// </summary>
    public abstract class SqlServerContext : EntityContext
    {
        /// <summary>
        /// Initializes new instance of the <see cref="SqlServerContext"/> class.
        /// </summary>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        protected SqlServerContext(IConnectionStringProvider connectionStringProvider, ICurrentIdentityProvider currentIdentityProvider)
            : base(connectionStringProvider, currentIdentityProvider)
        { }

        /// <summary>
        /// Configures context options.
        /// </summary>
        /// <param name="optionsBuilder">The <see cref="DbContextOptionsBuilder"/>.</param>
        protected override sealed void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            var connectionString = ConnectionStringProvider.GetConnectionString();
            optionsBuilder.UseSqlServer(connectionString, OnConfiguringSqlServer);
        }

        /// <summary>
        /// Invoked so that derived classes can further configure the SQL Server specific options.
        /// </summary>
        /// <param name="options">The <see cref="SqlServerDbContextOptionsBuilder"/>.</param>
        protected virtual void OnConfiguringSqlServer(SqlServerDbContextOptionsBuilder options)
        {
            return;
        }

        /// <summary>
        /// Handles <see cref="DbUpdateException"/> and returns a <see cref="RepositoryException"/> representing the handled exception.
        /// </summary>
        /// <param name="exception">The exception to handle.</param>
        /// <returns>A <see cref="RepositoryException"/> representing the handled exception.</returns>
        protected override RepositoryException HandleDbUpdateException(DbUpdateException exception)
        {
            RepositoryException? repositoryException = null;

            if (exception.InnerException is SqlException innerException)
            {
                if (IsSqlServerException(innerException, ReferenceConstraintErrorNumber))
                {
                    var constraintName = GetForeignKeyConstraintName(innerException);
                    repositoryException = new RepositoryConstraintException("A foreign key constraint was violated.", constraintName, exception);
                }
                else if (IsSqlServerException(innerException, UniqueConstraintErrorNumber) || IsSqlServerException(innerException, UniqueIndexErrorNumber))
                {
                    var constraintName = GetUniqueConstraintName(innerException);
                    repositoryException = new RepositoryConstraintException("A unique constraint or index was violated.", constraintName, exception);
                }
                else if (IsSqlServerException(innerException, DeadlockErrorNumber))
                {
                    repositoryException = new RepositoryDeadlockException("A deadlock occurred while performing operation.", exception);
                }
                else if (IsSqlServerException(innerException, ArithmeticOverflowErrorNumber))
                {
                    repositoryException = new RepositoryArithmeticOverflowException("An arithmetic overflow occurred while performing operation.", exception);
                }
                else if (IsSqlServerException(innerException, NullValueErrorNumber))
                {
                    repositoryException = new RepositoryNullValueException("A use of null value when null is not allowed.", exception);
                }
                else if (IsSqlServerException(innerException, DataTruncatedErrorNumber2019) || IsSqlServerException(innerException, DataTruncatedErrorNumber))
                {
                    repositoryException = new RepositoryDataTruncationException("Data was truncated while performing operation.", exception);
                }
            }

            if (repositoryException == null)
                repositoryException = new RepositoryException("An error occurred while updating the database.", exception);

            repositoryException.Entities = exception.Entries.Select(x => x.Entity).ToList().AsReadOnly();

            return repositoryException;
        }

        private string? GetForeignKeyConstraintName(SqlException innerException)
        {
            var foreignKeys = Model.GetEntityTypes().SelectMany(x => x.GetDeclaredForeignKeys());
            var foreignKeyConstraints = foreignKeys.SelectMany(index => index.GetMappedConstraints()).Select(x => x.Name);
            return FindConstraintName(innerException, foreignKeyConstraints);
        }

        private string? GetUniqueConstraintName(SqlException innerException)
        {
            var indexes = Model.GetEntityTypes().SelectMany(x => x.GetDeclaredIndexes().Where(index => index.IsUnique));
            var tableIndexNames = indexes.SelectMany(index => index.GetMappedTableIndexes()).Select(tableIndex => tableIndex.Name);
            var primaryKeys = Model.GetEntityTypes().SelectMany(x => x.GetDeclaredKeys());
            var primaryKeyNames = primaryKeys.SelectMany(key => key.GetMappedConstraints()).Select(x => x.Name);
            var constraintNames = tableIndexNames.Concat(primaryKeyNames);
            return FindConstraintName(innerException, constraintNames);
        }

        private static string? FindConstraintName(SqlException innerException, IEnumerable<string> constraintNames)
        {
            var exceptionMessage = innerException.Message;
            var matchingConstraintNames = constraintNames.Where(constraintName => exceptionMessage.Contains(constraintName, StringComparison.OrdinalIgnoreCase)).ToList();

            if (matchingConstraintNames.Count == 0)
                return null;

            if (matchingConstraintNames.Count == 1)
                return matchingConstraintNames[0];

            // If multiple matches are found, then the longest match is likely the correct one, as constraint names are often prefixed with table names or other identifiers.
            return matchingConstraintNames.OrderByDescending(x => x.Length).First();
        }

        private static bool IsSqlServerException(SqlException innerException, int errorNumber)
        {
            return innerException.Number == errorNumber;
        }

        private const int ReferenceConstraintErrorNumber = 547;
        private const int NullValueErrorNumber = 515;
        private const int DeadlockErrorNumber = 1205;
        private const int UniqueIndexErrorNumber = 2601;
        private const int UniqueConstraintErrorNumber = 2627;
        private const int ArithmeticOverflowErrorNumber = 8115;
        private const int DataTruncatedErrorNumber = 8152;
        private const int DataTruncatedErrorNumber2019 = 2628; // Detailed error number for SQL Server 2019 and later versions
    }
}
