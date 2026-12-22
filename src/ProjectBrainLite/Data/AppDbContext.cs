using System.IO;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ProjectBrainLite.Models;

namespace ProjectBrainLite.Data;

/// <summary>
/// Entity Framework Core database context for the local SQLite database.
/// </summary>
public class AppDbContext : DbContext
{
    private readonly string _databasePath;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppDbContext"/> class.
    /// </summary>
    /// <param name="databasePath">
    /// Optional SQLite database file path. When omitted, uses the default path in LocalApplicationData.
    /// </param>
    public AppDbContext(string? databasePath = null)
    {
        _databasePath = string.IsNullOrWhiteSpace(databasePath)
            ? DatabaseInitializer.GetDefaultDatabasePath()
            : databasePath;
    }

    /// <summary>
    /// Gets the <see cref="DbSet{TEntity}"/> for software projects.
    /// </summary>
    public DbSet<Project> Projects => Set<Project>();

    /// <summary>
    /// Gets the <see cref="DbSet{TEntity}"/> for project knowledge items.
    /// </summary>
    public DbSet<KnowledgeItem> KnowledgeItems => Set<KnowledgeItem>();

    /// <summary>
    /// Configures the SQLite connection with foreign key enforcement enabled.
    /// </summary>
    /// <param name="optionsBuilder">The EF Core options builder.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        string? directory = Path.GetDirectoryName(_databasePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var connectionStringBuilder = new SqliteConnectionStringBuilder
        {
            DataSource = _databasePath,
            ForeignKeys = true
        };

        optionsBuilder.UseSqlite(connectionStringBuilder.ToString());
    }

    /// <summary>
    /// Configures the two database tables, one-to-many relationship, cascade delete, index, and UTC timestamps.
    /// </summary>
    /// <param name="modelBuilder">The EF Core model builder.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var utcDateTimeConverter = new ValueConverter<DateTime, DateTime>(
            value => value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime(),
            value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("Projects");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired();

            entity.Property(p => p.Description)
                .IsRequired();

            entity.Property(p => p.Technologies)
                .IsRequired();

            entity.Property(p => p.GitHubUrl)
                .IsRequired(false);

            entity.Property(p => p.LocalPath)
                .IsRequired(false);

            entity.Property(p => p.CreatedAt)
                .IsRequired()
                .HasConversion(utcDateTimeConverter);
        });

        modelBuilder.Entity<KnowledgeItem>(entity =>
        {
            entity.ToTable("KnowledgeItems");
            entity.HasKey(k => k.Id);

            entity.Property(k => k.ProjectId)
                .IsRequired();

            entity.Property(k => k.Title)
                .IsRequired();

            entity.Property(k => k.Category)
                .IsRequired();

            entity.Property(k => k.Content)
                .IsRequired();

            entity.Property(k => k.CreatedAt)
                .IsRequired()
                .HasConversion(utcDateTimeConverter);

            entity.HasOne(k => k.Project)
                .WithMany(p => p.KnowledgeItems)
                .HasForeignKey(k => k.ProjectId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(k => k.ProjectId);
        });
    }
}
