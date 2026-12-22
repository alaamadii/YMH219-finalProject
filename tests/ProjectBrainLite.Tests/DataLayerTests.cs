using System.ComponentModel.DataAnnotations;
using System.IO;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProjectBrainLite.Data;
using ProjectBrainLite.Models;

namespace ProjectBrainLite.Tests;

/// <summary>
/// Automated verification tests for Phase 1 models, SQLite schema, validation, CRUD, and cascade behavior.
/// </summary>
public class DataLayerTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly string _databasePath;

    /// <summary>
    /// Prepares an isolated temporary SQLite database for each test run.
    /// </summary>
    public DataLayerTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "ProjectBrainLiteTests", Guid.NewGuid().ToString("N"));
        _databasePath = Path.Combine(_tempDirectory, "test.db");
        DatabaseInitializer.Initialize(_databasePath);
    }

    /// <summary>
    /// Cleans up temporary SQLite database files after each test.
    /// </summary>
    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void DefaultDatabasePath_IsInsideLocalApplicationData()
    {
        string expectedRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ProjectBrainLite");

        string actualPath = DatabaseInitializer.GetDefaultDatabasePath();

        Assert.StartsWith(expectedRoot, actualPath, StringComparison.OrdinalIgnoreCase);
        Assert.EndsWith(".db", actualPath, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void DatabaseInitializer_CreatesExactlyTwoExpectedTablesAndProjectIdIndex()
    {
        using var context = new AppDbContext(_databasePath);
        using var connection = context.Database.GetDbConnection();
        connection.Open();

        var tableNames = new List<string>();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%' ORDER BY name;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                tableNames.Add(reader.GetString(0));
            }
        }

        Assert.Equal(new[] { "KnowledgeItems", "Projects" }, tableNames);

        var indexNames = new List<string>();
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT name FROM sqlite_master WHERE type='index' AND tbl_name='KnowledgeItems';";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                indexNames.Add(reader.GetString(0));
            }
        }

        Assert.Contains(indexNames, name => name.Contains("ProjectId", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ProjectCrud_AddReadUpdateDelete_WorksAndPersistsAcrossShortLivedContexts()
    {
        var repository = new Repository<Project>(_databasePath);

        Project created = repository.Add(new Project
        {
            Name = "  Project Brain Lite  ",
            Description = "Geliştirici oryantasyon sistemi",
            Technologies = "C#, .NET 10, WinForms, SQLite",
            GitHubUrl = "https://github.com/alaamadii/YMH219-finalProject"
        });

        Assert.True(created.Id > 0);
        Assert.Equal("Project Brain Lite", created.Name);
        Assert.Equal(DateTimeKind.Utc, created.CreatedAt.Kind);

        var secondRepositoryInstance = new Repository<Project>(_databasePath);
        Project? loaded = secondRepositoryInstance.GetById(created.Id);
        Assert.NotNull(loaded);
        Assert.Equal("Project Brain Lite", loaded.Name);
        Assert.Equal("https://github.com/alaamadii/YMH219-finalProject", loaded.GitHubUrl);
        Assert.Equal(DateTimeKind.Utc, loaded.CreatedAt.Kind);

        DateTime originalCreatedAt = loaded.CreatedAt;
        loaded.Name = "Project Brain Lite v2";
        loaded.Description = "Güncellenmiş açıklama";
        loaded.GitHubUrl = "   ";
        secondRepositoryInstance.Update(loaded);

        Project? updated = new Repository<Project>(_databasePath).GetById(created.Id);
        Assert.NotNull(updated);
        Assert.Equal("Project Brain Lite v2", updated.Name);
        Assert.Equal("Güncellenmiş açıklama", updated.Description);
        Assert.Null(updated.GitHubUrl);
        Assert.Equal(originalCreatedAt, updated.CreatedAt);

        Assert.True(secondRepositoryInstance.Delete(created.Id));
        Assert.Null(new Repository<Project>(_databasePath).GetById(created.Id));
        Assert.Empty(new Repository<Project>(_databasePath).GetAll());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ProjectValidation_BlankName_ThrowsAndDoesNotInsert(string invalidName)
    {
        var repository = new Repository<Project>(_databasePath);

        var ex = Assert.Throws<ValidationException>(() => repository.Add(new Project
        {
            Name = invalidName,
            Description = "Test"
        }));

        Assert.Contains("Proje adı", ex.Message);
        Assert.Empty(repository.GetAll());
    }

    [Theory]
    [InlineData("not-a-url")]
    [InlineData("ftp://github.com/alaamadii/repo")]
    [InlineData("javascript:alert(1)")]
    public void ProjectValidation_InvalidGitHubUrl_ThrowsAndDoesNotInsert(string invalidUrl)
    {
        var repository = new Repository<Project>(_databasePath);

        var ex = Assert.Throws<ValidationException>(() => repository.Add(new Project
        {
            Name = "Geçerli Proje",
            GitHubUrl = invalidUrl
        }));

        Assert.Contains("HTTP", ex.Message);
        Assert.Empty(repository.GetAll());
    }

    [Fact]
    public void KnowledgeItemCrud_IsScopedToProjectAndSupportsAllAllowedCategories()
    {
        var projectRepository = new Repository<Project>(_databasePath);
        var knowledgeRepository = new Repository<KnowledgeItem>(_databasePath);

        Project projectA = projectRepository.Add(new Project { Name = "Proje A" });
        Project projectB = projectRepository.Add(new Project { Name = "Proje B" });

        foreach (string category in KnowledgeItem.AllowedCategories)
        {
            knowledgeRepository.Add(new KnowledgeItem
            {
                ProjectId = projectA.Id,
                Title = $"{category} Notu",
                Category = category,
                Content = $"{category} için detaylı içerik."
            });
        }

        KnowledgeItem projectBItem = knowledgeRepository.Add(new KnowledgeItem
        {
            ProjectId = projectB.Id,
            Title = "B Projesi Kurulumu",
            Category = "Kurulum",
            Content = "dotnet build çalıştırın."
        });

        List<KnowledgeItem> projectAItems = knowledgeRepository.Find(k => k.ProjectId == projectA.Id);
        List<KnowledgeItem> projectBItems = knowledgeRepository.Find(k => k.ProjectId == projectB.Id);

        Assert.Equal(4, projectAItems.Count);
        Assert.Single(projectBItems);
        Assert.Equal(projectBItem.Id, projectBItems[0].Id);

        projectBItem.Title = "B Projesi Güncel Kurulumu";
        projectBItem.Content = "dotnet test çalıştırın.";
        knowledgeRepository.Update(projectBItem);

        KnowledgeItem? updated = knowledgeRepository.GetById(projectBItem.Id);
        Assert.NotNull(updated);
        Assert.Equal("B Projesi Güncel Kurulumu", updated.Title);
        Assert.Equal("dotnet test çalıştırın.", updated.Content);

        Assert.True(knowledgeRepository.Delete(projectBItem.Id));
        Assert.Empty(knowledgeRepository.Find(k => k.ProjectId == projectB.Id));
        Assert.Equal(4, knowledgeRepository.Find(k => k.ProjectId == projectA.Id).Count);
    }

    [Fact]
    public void KnowledgeItemValidation_RejectsInvalidFieldsAndForeignKey()
    {
        var projectRepository = new Repository<Project>(_databasePath);
        var knowledgeRepository = new Repository<KnowledgeItem>(_databasePath);
        Project project = projectRepository.Add(new Project { Name = "Doğrulama Projesi" });

        Assert.Throws<ValidationException>(() => knowledgeRepository.Add(new KnowledgeItem
        {
            ProjectId = 0,
            Title = "Başlık",
            Category = "Kurulum",
            Content = "İçerik"
        }));

        Assert.Throws<ValidationException>(() => knowledgeRepository.Add(new KnowledgeItem
        {
            ProjectId = project.Id,
            Title = "   ",
            Category = "Kurulum",
            Content = "İçerik"
        }));

        Assert.Throws<ValidationException>(() => knowledgeRepository.Add(new KnowledgeItem
        {
            ProjectId = project.Id,
            Title = "Başlık",
            Category = "GeçersizKategori",
            Content = "İçerik"
        }));

        Assert.Throws<ValidationException>(() => knowledgeRepository.Add(new KnowledgeItem
        {
            ProjectId = project.Id,
            Title = "Başlık",
            Category = "Kurulum",
            Content = ""
        }));

        Assert.Throws<InvalidOperationException>(() => knowledgeRepository.Add(new KnowledgeItem
        {
            ProjectId = 99999,
            Title = "Yetim Kayıt",
            Category = "Diğer",
            Content = "Olmayan proje kimliği"
        }));

        Assert.Empty(knowledgeRepository.GetAll());
    }

    [Fact]
    public void DeleteProject_CascadesToItsKnowledgeItemsOnly()
    {
        var projectRepository = new Repository<Project>(_databasePath);
        var knowledgeRepository = new Repository<KnowledgeItem>(_databasePath);

        Project projectToDelete = projectRepository.Add(new Project { Name = "Silinecek Proje" });
        Project projectToKeep = projectRepository.Add(new Project { Name = "Korunacak Proje" });

        knowledgeRepository.Add(new KnowledgeItem
        {
            ProjectId = projectToDelete.Id,
            Title = "Kurulum",
            Category = "Kurulum",
            Content = "Silinecek bilgi 1"
        });
        knowledgeRepository.Add(new KnowledgeItem
        {
            ProjectId = projectToDelete.Id,
            Title = "Mimari",
            Category = "Mimari",
            Content = "Silinecek bilgi 2"
        });

        KnowledgeItem keptItem = knowledgeRepository.Add(new KnowledgeItem
        {
            ProjectId = projectToKeep.Id,
            Title = "Veritabanı",
            Category = "Veritabanı",
            Content = "Korunacak bilgi"
        });

        Assert.True(projectRepository.Delete(projectToDelete.Id));

        Assert.Null(projectRepository.GetById(projectToDelete.Id));
        Assert.Empty(knowledgeRepository.Find(k => k.ProjectId == projectToDelete.Id));

        Assert.NotNull(projectRepository.GetById(projectToKeep.Id));
        List<KnowledgeItem> remainingItems = knowledgeRepository.GetAll();
        Assert.Single(remainingItems);
        Assert.Equal(keptItem.Id, remainingItems[0].Id);
    }

    [Fact]
    public void DatabaseInitializer_UpgradesExistingDatabaseMissingLocalPathColumn()
    {
        string legacyDir = Path.Combine(_tempDirectory, "legacy");
        Directory.CreateDirectory(legacyDir);
        string legacyDb = Path.Combine(legacyDir, "legacy.db");

        using (var conn = new SqliteConnection($"Data Source={legacyDb}"))
        {
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE Projects (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Description TEXT NOT NULL,
                    Technologies TEXT NOT NULL,
                    GitHubUrl TEXT NULL,
                    CreatedAt TEXT NOT NULL
                );
                INSERT INTO Projects (Name, Description, Technologies, GitHubUrl, CreatedAt)
                VALUES ('Eski Proje', 'Açıklama', 'C#', NULL, '2026-12-21 10:00:00');";
            cmd.ExecuteNonQuery();
        }

        DatabaseInitializer.Initialize(legacyDb);

        var repo = new Repository<Project>(legacyDb);
        List<Project> all = repo.GetAll();
        Assert.Single(all);
        Assert.Equal("Eski Proje", all[0].Name);
        Assert.Null(all[0].LocalPath);

        all[0].LocalPath = @"C:\Projects\EskiProje";
        repo.Update(all[0]);

        Project? reloaded = repo.GetById(all[0].Id);
        Assert.NotNull(reloaded);
        Assert.Equal(@"C:\Projects\EskiProje", reloaded.LocalPath);
    }

    [Fact]
    public void EmptyDatabaseAndMissingRecords_HandledWithoutCrash()
    {
        var projectRepository = new Repository<Project>(_databasePath);
        var knowledgeRepository = new Repository<KnowledgeItem>(_databasePath);

        Assert.Empty(projectRepository.GetAll());
        Assert.Empty(knowledgeRepository.GetAll());
        Assert.Null(projectRepository.GetById(12345));
        Assert.Null(projectRepository.GetById(0));
        Assert.False(projectRepository.Delete(12345));
        Assert.False(projectRepository.Delete(-1));

        Assert.Throws<KeyNotFoundException>(() => projectRepository.Update(new Project
        {
            Id = 12345,
            Name = "Mevcut Olmayan"
        }));
    }
}
