using System.Linq.Expressions;
using ProjectBrainLite.Models;

namespace ProjectBrainLite.Data;

/// <summary>
/// Defines generic CRUD data access operations for persistent entities.
/// </summary>
/// <typeparam name="T">The entity type inheriting from <see cref="BaseEntity"/>.</typeparam>
public interface IRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Returns all records of type <typeparamref name="T"/> ordered by identifier.
    /// </summary>
    /// <returns>A list of all stored entities.</returns>
    List<T> GetAll();

    /// <summary>
    /// Returns all records of type <typeparamref name="T"/> matching the given filter predicate.
    /// </summary>
    /// <param name="predicate">Filter expression to apply.</param>
    /// <returns>A list of matching entities.</returns>
    List<T> Find(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Returns a single entity by its primary key identifier, or <see langword="null"/> if not found.
    /// </summary>
    /// <param name="id">The entity identifier.</param>
    /// <returns>The matching entity, or <see langword="null"/>.</returns>
    T? GetById(int id);

    /// <summary>
    /// Validates and inserts a new entity into the database.
    /// </summary>
    /// <param name="entity">The entity to insert.</param>
    /// <returns>The persisted entity with its generated identifier.</returns>
    T Add(T entity);

    /// <summary>
    /// Validates and updates an existing entity in the database.
    /// </summary>
    /// <param name="entity">The entity containing updated values.</param>
    void Update(T entity);

    /// <summary>
    /// Deletes an entity by its primary key identifier.
    /// </summary>
    /// <param name="id">The identifier of the entity to delete.</param>
    /// <returns><see langword="true"/> if the record existed and was deleted; otherwise, <see langword="false"/>.</returns>
    bool Delete(int id);
}
