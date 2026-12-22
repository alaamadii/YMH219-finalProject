using System.IO;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ProjectBrainLite.Data;

/// <summary>
/// Resolves the local SQLite database location and initializes the schema on first run.
/// </summary>
public static class DatabaseInitializer
{
    private const string ApplicationFolderName = "ProjectBrainLite";
    private const string DatabaseFileName = "projectbrainlite.db";

    /// <summary>
    /// Returns the default database file path inside the current user's LocalApplicationData folder.
    /// </summary>
    /// <returns>The full file path to the SQLite database.</returns>
    public static string GetDefaultDatabasePath()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(localAppData, ApplicationFolderName, DatabaseFileName);
    }

    /// <summary>
    /// Ensures the database directory exists and creates the SQLite schema if it does not already exist.
    /// </summary>
    /// <param name="databasePath">
    /// Optional SQLite database file path. When omitted, uses <see cref="GetDefaultDatabasePath"/>.
    /// </param>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the local database directory or schema cannot be created.
    /// </exception>
    public static void Initialize(string? databasePath = null)
    {
        string resolvedPath = string.IsNullOrWhiteSpace(databasePath)
            ? GetDefaultDatabasePath()
            : databasePath;

        try
        {
            string? directory = Path.GetDirectoryName(resolvedPath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using var context = new AppDbContext(resolvedPath);
            context.Database.EnsureCreated();
            EnsureProjectsLocalPathColumn(context);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SqliteException or DbUpdateException)
        {
            throw new InvalidOperationException(
                "Yerel veritabanı başlatılamadı. Lütfen disk izinlerini ve dosya yolunu kontrol edin.",
                ex);
        }
    }

    private static void EnsureProjectsLocalPathColumn(AppDbContext context)
    {
        var connection = context.Database.GetDbConnection();
        bool shouldClose = connection.State != System.Data.ConnectionState.Open;
        if (shouldClose)
        {
            connection.Open();
        }

        try
        {
            bool hasColumn = false;
            using (var checkCmd = connection.CreateCommand())
            {
                checkCmd.CommandText = "PRAGMA table_info('Projects');";
                using var reader = checkCmd.ExecuteReader();
                while (reader.Read())
                {
                    if (string.Equals(reader.GetString(1), "LocalPath", StringComparison.OrdinalIgnoreCase))
                    {
                        hasColumn = true;
                        break;
                    }
                }
            }

            if (!hasColumn)
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = "ALTER TABLE Projects ADD COLUMN LocalPath TEXT NULL;";
                alterCmd.ExecuteNonQuery();
            }
        }
        finally
        {
            if (shouldClose)
            {
                connection.Close();
            }
        }
    }
}
