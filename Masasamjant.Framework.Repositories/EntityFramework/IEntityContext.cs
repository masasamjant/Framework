using Masasamjant.ComponentModel;
using Masasamjant.Repositories.Abstractions;

namespace Masasamjant.Repositories.EntityFramework
{
    /// <summary>
    /// Represents repository context using Entity Framework.
    /// </summary>
    public interface IEntityContext : IWork
    {
        /// <summary>
        /// Gets the async query execution.
        /// </summary>
        IAsyncQueryExecution AsyncQueryExecution { get; }

        /// <summary>
        /// Add specified <typeparamref name="TEntity"/> instance to repository.
        /// </summary>
        /// <typeparam name="TEntity">The type of the entity.</typeparam>
        /// <param name="entity">The instance to add.</param>
        /// <returns>A added <typeparamref name="TEntity"/> instance.</returns>
        /// <exception cref="RepositoryException">If adding <paramref name="entity"/> fails.</exception>
        Task<TEntity> AddEntityAsync<TEntity>(TEntity entity) where TEntity : class;

        /// <summary>
        /// Finds <typeparamref name="TEntity"/> entity with specified identifier.
        /// </summary>
        /// <typeparam name="TEntity">The type of the entity.</typeparam>
        /// <typeparam name="TIdentifier">The type of the entity identifier.</typeparam>
        /// <param name="identifier">The entity identifier.</param>
        /// <returns>A found <typeparamref name="TEntity"/> or <c>null</c>.</returns>
        Task<TEntity?> FindAsync<TEntity, TIdentifier>(TIdentifier identifier) where TEntity : class where TIdentifier : IEquatable<TIdentifier>;

        /// <summary>
        /// Query <typeparamref name="TEntity"/> entities.
        /// </summary>
        /// <typeparam name="TEntity">The type of the entities to query.</typeparam>
        /// <returns>A query of <typeparamref name="TEntity"/>.</returns>
        IQueryable<TEntity> Query<TEntity>() where TEntity : class;

        /// <summary>
        /// Remove specified <typeparamref name="TEntity"/> instance from repository.
        /// </summary>
        /// <typeparam name="TEntity">The type of the entity.</typeparam>
        /// <param name="entity">The instance to remove.</param>
        /// <returns>A removed <typeparamref name="TEntity"/> instance.</returns>
        /// <exception cref="RepositoryException">If removing <paramref name="entity"/> fails.</exception>
        Task<TEntity> RemoveEntityAsync<TEntity>(TEntity entity) where TEntity : class;

        /// <summary>
        /// Update specified <typeparamref name="TEntity"/> instance in repository.
        /// </summary>
        /// <typeparam name="TEntity">The type of the entity.</typeparam>
        /// <param name="entity">The instance to update.</param>
        /// <returns>A updated <typeparamref name="TEntity"/> instance.</returns>
        /// <exception cref="RepositoryException">If updating <paramref name="entity"/> fails.</exception>
        Task<TEntity> UpdateEntityAsync<TEntity>(TEntity entity) where TEntity : class;
    }
}
