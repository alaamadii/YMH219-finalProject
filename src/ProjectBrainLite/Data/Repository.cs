using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq.Expressions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProjectBrainLite.Models;

namespace ProjectBrainLite.Data;

/// <summary>
/// Generic EF Core repository implementing short-lived <see cref="AppDbContext"/> operations.
/// </summary>
/// <typeparam name="T">The entity type inheriting from <see cref="BaseEntity"/>.</typeparam>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    private readonly string _databasePath;

    /// <summary>
    /// Initializes a new instance of the <see cref="Repository{T}"/> class.
    /// </summary>
    /// <param name="databasePath">
    /// Optional SQLite database file path. When omitted, uses <see cref="DatabaseInitializer.GetDefaultDatabasePath"/>.
    /// </param>
    public Repository(string? databasePath = null)
    {
        _databasePath = string.IsNullOrWhiteSpace(databasePath)
            ? DatabaseInitializer.GetDefaultDatabasePath()
            : databasePath;
    }

    /// <inheritdoc />
    public List<T> GetAll()
    {
        try
        {
            using var context = new AppDbContext(_databasePath);
            return context.Set<T>()
                .AsNoTracking()
                .OrderBy(entity => entity.Id)
                .ToList();
        }
        catch (Exception ex) when (ex is SqliteException or IOException)
        {
            throw new InvalidOperationException("Kayıtlar veritabanından okunamadı.", ex);
        }
    }

    /// <inheritdoc />
    public List<T> Find(Expression<Func<T, bool>> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        try
        {
            using var context = new AppDbContext(_databasePath);
            return context.Set<T>()
                .AsNoTracking()
                .Where(predicate)
                .OrderBy(entity => entity.Id)
                .ToList();
        }
        catch (Exception ex) when (ex is SqliteException or IOException)
        {
            throw new InvalidOperationException("Filtrelenmiş kayıtlar veritabanından okunamadı.", ex);
        }
    }

    /// <inheritdoc />
    public T? GetById(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        try
        {
            using var context = new AppDbContext(_databasePath);
            return context.Set<T>()
                .AsNoTracking()
                .FirstOrDefault(entity => entity.Id == id);
        }
        catch (Exception ex) when (ex is SqliteException or IOException)
        {
            throw new InvalidOperationException("Kayıt veritabanından okunamadı.", ex);
        }
    }

    /// <inheritdoc />
    public T Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        entity.Validate();

        try
        {
            using var context = new AppDbContext(_databasePath);
            context.Set<T>().Add(entity);
            context.SaveChanges();
            return entity;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException(
                "Kayıt eklenemedi. İlişkili proje kaydının mevcut olduğunu kontrol edin.",
                ex);
        }
        catch (Exception ex) when (ex is SqliteException or IOException)
        {
            throw new InvalidOperationException("Kayıt veritabanına yazılamadı.", ex);
        }
    }

    /// <inheritdoc />
    public void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (entity.Id <= 0)
        {
            throw new ValidationException("Güncellenecek kaydın kimliği geçersiz.");
        }

        entity.Validate();

        try
        {
            using var context = new AppDbContext(_databasePath);
            T? existing = context.Set<T>().Find(entity.Id);

            if (existing is null)
            {
                throw new KeyNotFoundException($"Güncellenecek kayıt bulunamadı (Id: {entity.Id}).");
            }

            DateTime originalCreatedAt = existing.CreatedAt;
            context.Entry(existing).CurrentValues.SetValues(entity);
            existing.CreatedAt = originalCreatedAt;

            context.SaveChanges();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException(
                "Kayıt güncellenemedi. İlişkili verilerin geçerli olduğunu kontrol edin.",
                ex);
        }
        catch (Exception ex) when (ex is SqliteException or IOException)
        {
            throw new InvalidOperationException("Kayıt veritabanında güncellenemedi.", ex);
        }
    }

    /// <inheritdoc />
    public bool Delete(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        try
        {
            using var context = new AppDbContext(_databasePath);
            T? existing = context.Set<T>().Find(id);

            if (existing is null)
            {
                return false;
            }

            context.Set<T>().Remove(existing);
            context.SaveChanges();
            return true;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Kayıt silinemedi.", ex);
        }
        catch (Exception ex) when (ex is SqliteException or IOException)
        {
            throw new InvalidOperationException("Kayıt veritabanından silinemedi.", ex);
        }
    }
}
