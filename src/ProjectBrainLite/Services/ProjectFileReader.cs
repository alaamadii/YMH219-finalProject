using System.IO;
using System.Text;
using ProjectBrainLite.Models;

namespace ProjectBrainLite.Services;

/// <summary>
/// Safely scans a project's local folder or file to extract readable documentation, code context,
/// summary metadata, and auto-imported <see cref="KnowledgeItem"/> entries.
/// </summary>
public static class ProjectFileReader
{
    /// <summary>
    /// Default character budget for cloud AI providers with large context windows (e.g., Gemini).
    /// </summary>
    public const int DefaultLargeContextChars = 110_000;

    /// <summary>
    /// Compact character budget for small local models (e.g., local Ollama 1.5B–3B).
    /// </summary>
    public const int DefaultLocalContextChars = 24_000;

    private const int MaxSingleFileCharacters = 10_000;
    private const int MaxKnowledgeContentCharacters = 12_000;
    private const long MaxFileSizeBytes = 250_000;
    private const int MaxCollectedReadableFiles = 2_000;
    private const int MaxListedFiles = 120;
    private const int MaxAutoImportedDocs = 30;

    private static readonly HashSet<string> IgnoredDirectories = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", ".vs", ".idea", ".vscode", "bin", "obj", "node_modules",
        "packages", "dist", "build", "out", "target", ".venv", "venv",
        "__pycache__", "TestResults", "artifacts", ".next", ".nuxt", "coverage",
        "Library", "Temp", "Logs", "UserSettings", "UnityTemp",
        "UnityPackageCache", "UnityRecoveryLogs", "StaticCheck"
    };

    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".md", ".txt", ".cs", ".csproj", ".sln", ".slnx", ".json", ".xml", ".xaml",
        ".py", ".js", ".jsx", ".ts", ".tsx", ".java", ".kt", ".go", ".rs",
        ".c", ".cpp", ".h", ".hpp", ".html", ".htm", ".css", ".scss",
        ".sql", ".yml", ".yaml", ".toml", ".ini", ".cfg", ".props", ".targets",
        ".razor", ".cshtml", ".php", ".rb", ".swift", ".dart", ".iss", ".sh", ".ps1"
    };

    /// <summary>
    /// Reads prioritized documentation and source context across the full project tree using breadth-first search.
    /// </summary>
    /// <param name="localPath">Optional local file or directory path.</param>
    /// <param name="maxTotalCharacters">Maximum total characters to return.</param>
    /// <returns>Formatted context text, or an empty string when no readable content is available.</returns>
    public static string ReadProjectContext(string? localPath, int maxTotalCharacters = DefaultLargeContextChars)
    {
        if (string.IsNullOrWhiteSpace(localPath))
        {
            return string.Empty;
        }

        string trimmedPath = localPath.Trim();

        try
        {
            if (File.Exists(trimmedPath))
            {
                return ReadSingleFileContext(trimmedPath, maxTotalCharacters);
            }

            if (Directory.Exists(trimmedPath))
            {
                return ReadDirectoryContext(trimmedPath, maxTotalCharacters);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return $"[Yerel proje yolu okunamadı: {ex.Message}]";
        }

        return string.Empty;
    }

    /// <summary>
    /// Extracts documentation files from the project's local folder or file as categorized <see cref="KnowledgeItem"/> entries.
    /// </summary>
    /// <param name="projectId">Owning project identifier.</param>
    /// <param name="localPath">Local folder or file path.</param>
    /// <returns>A list of ready-to-save <see cref="KnowledgeItem"/> entries.</returns>
    public static List<KnowledgeItem> ExtractKnowledgeItems(int projectId, string? localPath)
    {
        var items = new List<KnowledgeItem>();
        if (projectId <= 0 || string.IsNullOrWhiteSpace(localPath))
        {
            return items;
        }

        string trimmedPath = localPath.Trim();

        try
        {
            if (File.Exists(trimmedPath))
            {
                if (!IsSensitiveFile(trimmedPath) && IsReadableProjectFile(trimmedPath))
                {
                    string content = ReadTextSafe(trimmedPath, MaxKnowledgeContentCharacters);
                    if (!string.IsNullOrWhiteSpace(content))
                    {
                        string fileName = Path.GetFileName(trimmedPath);
                        items.Add(new KnowledgeItem
                        {
                            ProjectId = projectId,
                            Title = BuildCleanDocTitle(fileName, content),
                            Category = InferCategory(fileName, content),
                            Content = content
                        });
                    }
                }

                return items;
            }

            if (!Directory.Exists(trimmedPath))
            {
                return items;
            }

            List<string> readableFiles = CollectReadableFilesBreadthFirst(trimmedPath);
            List<string> docFiles = readableFiles
                .Where(file => IsDocumentationFileForImport(trimmedPath, file))
                .OrderBy(file => GetPriorityRank(trimmedPath, file))
                .ThenBy(file => Path.GetRelativePath(trimmedPath, file), StringComparer.OrdinalIgnoreCase)
                .Take(MaxAutoImportedDocs)
                .ToList();

            var usedTitles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string docFile in docFiles)
            {
                var info = new FileInfo(docFile);
                if (info.Length == 0 || info.Length > MaxFileSizeBytes)
                {
                    continue;
                }

                string content = ReadTextSafe(docFile, MaxKnowledgeContentCharacters);
                if (string.IsNullOrWhiteSpace(content))
                {
                    continue;
                }

                string relativePath = Path.GetRelativePath(trimmedPath, docFile).Replace('\\', '/');
                string title = BuildCleanDocTitle(relativePath, content);
                if (!usedTitles.Add(title))
                {
                    title = relativePath;
                    usedTitles.Add(title);
                }

                items.Add(new KnowledgeItem
                {
                    ProjectId = projectId,
                    Title = title,
                    Category = InferCategory(relativePath, content),
                    Content = content
                });
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Return whatever was safely extracted.
        }

        return items;
    }

    /// <summary>
    /// Detects a brief project summary and technology stack from files inside <paramref name="localPath"/>.
    /// </summary>
    /// <param name="localPath">Local folder or file path.</param>
    /// <returns>Detected description and comma-separated technologies (either may be empty).</returns>
    public static (string Description, string Technologies) InspectProjectMetadata(string? localPath)
    {
        if (string.IsNullOrWhiteSpace(localPath))
        {
            return (string.Empty, string.Empty);
        }

        string trimmedPath = localPath.Trim();
        if (!Directory.Exists(trimmedPath))
        {
            return (string.Empty, string.Empty);
        }

        try
        {
            List<string> readableFiles = CollectReadableFilesBreadthFirst(trimmedPath);
            string description = ExtractSummaryFromReadmeOrGdd(trimmedPath, readableFiles);
            string technologies = DetectTechnologies(trimmedPath, readableFiles);
            return (description, technologies);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return (string.Empty, string.Empty);
        }
    }

    private static string ReadSingleFileContext(string filePath, int maxTotalCharacters)
    {
        if (IsSensitiveFile(filePath))
        {
            return "[Güvenlik nedeniyle gizli anahtar veya ortam dosyası AI bağlamına eklenmedi.]";
        }

        var info = new FileInfo(filePath);
        if (info.Length > MaxFileSizeBytes * 3)
        {
            return $"[Seçili dosya ({info.Name}) çok büyük olduğu için tamamı okunamadı.]";
        }

        string content = ReadTextSafe(filePath, maxTotalCharacters);
        if (string.IsNullOrWhiteSpace(content))
        {
            return string.Empty;
        }

        var sb = new StringBuilder();
        sb.AppendLine($"Dosya: {info.Name}");
        sb.AppendLine(content);
        return sb.ToString().TrimEnd();
    }

    private static string ReadDirectoryContext(string rootDirectory, int maxTotalCharacters)
    {
        List<string> readableFiles = CollectReadableFilesBreadthFirst(rootDirectory);
        if (readableFiles.Count == 0)
        {
            return string.Empty;
        }

        List<string> prioritized = readableFiles
            .OrderBy(file => GetPriorityRank(rootDirectory, file))
            .ThenBy(file => Path.GetRelativePath(rootDirectory, file), StringComparer.OrdinalIgnoreCase)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine("Öncelikli Proje Dosyaları Listesi:");
        foreach (string file in prioritized.Take(MaxListedFiles))
        {
            sb.AppendLine("- " + Path.GetRelativePath(rootDirectory, file).Replace('\\', '/'));
        }

        if (prioritized.Count > MaxListedFiles)
        {
            sb.AppendLine($"- ... (+{prioritized.Count - MaxListedFiles} okunabilir dosya daha)");
        }

        sb.AppendLine();

        foreach (string file in prioritized)
        {
            if (sb.Length >= maxTotalCharacters)
            {
                sb.AppendLine("[Not: Dosya bağlamı boyut sınırına ulaşıldı; kalan düşük öncelikli dosyalar kısaltıldı.]");
                break;
            }

            var info = new FileInfo(file);
            if (info.Length == 0 || info.Length > MaxFileSizeBytes)
            {
                continue;
            }

            int remaining = maxTotalCharacters - sb.Length;
            int allowance = Math.Min(MaxSingleFileCharacters, remaining - 140);
            if (allowance < 200)
            {
                break;
            }

            string content = ReadTextSafe(file, allowance);
            if (string.IsNullOrWhiteSpace(content))
            {
                continue;
            }

            string relativePath = Path.GetRelativePath(rootDirectory, file).Replace('\\', '/');
            sb.AppendLine($"--- DOSYA: {relativePath} ---");
            sb.AppendLine(content);
            sb.AppendLine();
        }

        return sb.ToString().TrimEnd();
    }

    private static List<string> CollectReadableFilesBreadthFirst(string rootDirectory)
    {
        var results = new List<string>();
        var queue = new Queue<string>();
        queue.Enqueue(rootDirectory);

        while (queue.Count > 0 && results.Count < MaxCollectedReadableFiles)
        {
            string current = queue.Dequeue();

            IEnumerable<string> files;
            try
            {
                files = Directory.EnumerateFiles(current);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                continue;
            }

            foreach (string file in files)
            {
                if (IsReadableProjectFile(file))
                {
                    results.Add(file);
                    if (results.Count >= MaxCollectedReadableFiles)
                    {
                        break;
                    }
                }
            }

            if (results.Count >= MaxCollectedReadableFiles)
            {
                break;
            }

            IEnumerable<string> subDirs;
            try
            {
                subDirs = Directory.EnumerateDirectories(current);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                continue;
            }

            foreach (string subDir in subDirs)
            {
                string dirName = Path.GetFileName(subDir);
                if (IgnoredDirectories.Contains(dirName))
                {
                    continue;
                }

                queue.Enqueue(subDir);
            }
        }

        return results;
    }

    private static bool IsDocumentationFileForImport(string rootDirectory, string filePath)
    {
        string relative = Path.GetRelativePath(rootDirectory, filePath).Replace('\\', '/');
        string fileName = Path.GetFileName(filePath);
        string ext = Path.GetExtension(filePath);

        if (relative.Contains("ExternalAssets/", StringComparison.OrdinalIgnoreCase)
            || relative.Contains("Previews/", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (fileName.StartsWith("LICENSE", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals("ProjectVersion.txt", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (ext.Equals(".md", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return ext.Equals(".txt", StringComparison.OrdinalIgnoreCase)
            && (relative.Contains("/docs/", StringComparison.OrdinalIgnoreCase)
                || relative.StartsWith("docs/", StringComparison.OrdinalIgnoreCase)
                || fileName.StartsWith("README", StringComparison.OrdinalIgnoreCase));
    }

    private static string BuildCleanDocTitle(string relativePath, string content)
    {
        string fileNameNoExt = Path.GetFileNameWithoutExtension(relativePath);

        foreach (string rawLine in content.Split('\n').Take(6))
        {
            string line = rawLine.Trim();
            if (line.StartsWith("# "))
            {
                string heading = line[2..].Trim();
                if (!string.IsNullOrWhiteSpace(heading) && heading.Length <= 80)
                {
                    return $"{heading} ({fileNameNoExt})";
                }
            }
        }

        return relativePath;
    }

    private static string InferCategory(string relativePath, string content)
    {
        string upperPath = relativePath.ToUpperInvariant();

        if (upperPath.Contains("DB")
            || upperPath.Contains("DATA")
            || upperPath.Contains("SQL")
            || upperPath.Contains("SCHEMA")
            || upperPath.Contains("VERITABAN"))
        {
            return "Veritabanı";
        }

        if (upperPath.Contains("SETUP")
            || upperPath.Contains("INSTALL")
            || upperPath.Contains("KURULUM")
            || upperPath.Contains("README")
            || upperPath.Contains("IMPORT_GUIDE")
            || upperPath.Contains("ANDROID"))
        {
            return "Kurulum";
        }

        if (upperPath.Contains("ARCH")
            || upperPath.Contains("MIMARI")
            || upperPath.Contains("GDD")
            || upperPath.Contains("DESIGN")
            || upperPath.Contains("SPEC")
            || upperPath.Contains("REQUIREMENT")
            || upperPath.Contains("ART_DIRECTION"))
        {
            return "Mimari";
        }

        if (content.Contains("SQLite", StringComparison.OrdinalIgnoreCase)
            || content.Contains("PostgreSQL", StringComparison.OrdinalIgnoreCase)
            || content.Contains("CREATE TABLE", StringComparison.OrdinalIgnoreCase))
        {
            return "Veritabanı";
        }

        return "Diğer";
    }

    private static string ExtractSummaryFromReadmeOrGdd(string rootDirectory, List<string> readableFiles)
    {
        string? primaryDoc = readableFiles
            .OrderBy(file => GetPriorityRank(rootDirectory, file))
            .FirstOrDefault(file =>
            {
                string name = Path.GetFileName(file);
                return name.StartsWith("README", StringComparison.OrdinalIgnoreCase)
                    || name.Equals("GDD.md", StringComparison.OrdinalIgnoreCase)
                    || name.Equals("SPEC.md", StringComparison.OrdinalIgnoreCase);
            });

        if (primaryDoc is null)
        {
            return string.Empty;
        }

        string text = ReadTextSafe(primaryDoc, 2000);
        var lines = new List<string>();
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#') || line.StartsWith("```") || line.StartsWith('|') || line.StartsWith("---"))
            {
                if (lines.Count > 0)
                {
                    break;
                }

                continue;
            }

            lines.Add(line.TrimStart('-', '*', ' '));
            if (string.Join(" ", lines).Length >= 220)
            {
                break;
            }
        }

        string summary = string.Join(" ", lines).Trim();
        return summary.Length > 280 ? summary[..277].TrimEnd() + "..." : summary;
    }

    private static string DetectTechnologies(string rootDirectory, List<string> readableFiles)
    {
        var detected = new List<string>();
        void AddTech(string tech)
        {
            if (!detected.Contains(tech, StringComparer.OrdinalIgnoreCase))
            {
                detected.Add(tech);
            }
        }

        bool hasUnity = readableFiles.Any(f =>
            Path.GetFileName(f).Equals("ProjectVersion.txt", StringComparison.OrdinalIgnoreCase)
            || f.Contains("Unity", StringComparison.OrdinalIgnoreCase));
        if (hasUnity) AddTech("Unity");

        if (readableFiles.Any(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))) AddTech("C#");
        if (readableFiles.Any(f => f.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))) AddTech(".NET");
        if (readableFiles.Any(f => f.EndsWith(".py", StringComparison.OrdinalIgnoreCase))) AddTech("Python");
        if (readableFiles.Any(f => f.EndsWith(".ts", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".tsx", StringComparison.OrdinalIgnoreCase))) AddTech("TypeScript");
        else if (readableFiles.Any(f => f.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jsx", StringComparison.OrdinalIgnoreCase))) AddTech("JavaScript");
        if (readableFiles.Any(f => f.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))) AddTech("SQL");
        if (readableFiles.Any(f => f.Contains("Blender", StringComparison.OrdinalIgnoreCase))) AddTech("Blender");

        if (File.Exists(Path.Combine(rootDirectory, "package.json"))) AddTech("Node.js");

        return string.Join(", ", detected);
    }

    private static bool IsReadableProjectFile(string filePath)
    {
        if (IsSensitiveFile(filePath))
        {
            return false;
        }

        string ext = Path.GetExtension(filePath);
        if (SupportedExtensions.Contains(ext))
        {
            return true;
        }

        string fileName = Path.GetFileName(filePath);
        return fileName.Equals("Dockerfile", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals("Makefile", StringComparison.OrdinalIgnoreCase)
            || fileName.StartsWith("README", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsSensitiveFile(string filePath)
    {
        string name = Path.GetFileName(filePath);
        string ext = Path.GetExtension(filePath);

        if (name.Equals(".env", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith(".env.", StringComparison.OrdinalIgnoreCase)
            || name.Equals("appsettings.local.json", StringComparison.OrdinalIgnoreCase)
            || name.Equals("NuGet.Config.local", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (ext.Equals(".pfx", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".snk", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".key", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".pem", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".db", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".sqlite", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return name.Contains("secret", StringComparison.OrdinalIgnoreCase)
            || name.Contains("credential", StringComparison.OrdinalIgnoreCase);
    }

    private static int GetPriorityRank(string rootDirectory, string filePath)
    {
        string fileName = Path.GetFileName(filePath);
        string relative = Path.GetRelativePath(rootDirectory, filePath).Replace('\\', '/');
        string ext = Path.GetExtension(filePath);

        bool isExternalOrPreview = relative.Contains("ExternalAssets/", StringComparison.OrdinalIgnoreCase)
            || relative.Contains("Previews/", StringComparison.OrdinalIgnoreCase);
        if (isExternalOrPreview)
        {
            return 9;
        }

        if (fileName.StartsWith("README", StringComparison.OrdinalIgnoreCase)) return 0;

        bool isInDocs = relative.StartsWith("docs/", StringComparison.OrdinalIgnoreCase)
            || relative.Contains("/docs/", StringComparison.OrdinalIgnoreCase);
        if (isInDocs && ext.Equals(".md", StringComparison.OrdinalIgnoreCase)) return 1;

        if (ext.Equals(".md", StringComparison.OrdinalIgnoreCase)) return 2;

        if (ext.Equals(".csproj", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals("package.json", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals("requirements.txt", StringComparison.OrdinalIgnoreCase)
            || fileName.Equals("ProjectVersion.txt", StringComparison.OrdinalIgnoreCase)) return 3;

        if (relative.Contains("/Scripts/", StringComparison.OrdinalIgnoreCase)
            || relative.StartsWith("src/", StringComparison.OrdinalIgnoreCase)
            || fileName.StartsWith("Program.", StringComparison.OrdinalIgnoreCase)
            || fileName.StartsWith("Main", StringComparison.OrdinalIgnoreCase)) return 4;

        if (ext.Equals(".cs", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".py", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".ts", StringComparison.OrdinalIgnoreCase)
            || ext.Equals(".js", StringComparison.OrdinalIgnoreCase)) return 5;

        return 7;
    }

    private static string ReadTextSafe(string filePath, int maxChars)
    {
        try
        {
            string raw = File.ReadAllText(filePath, Encoding.UTF8);
            if (raw.Contains('\0'))
            {
                return string.Empty;
            }

            return raw.Length <= maxChars
                ? raw.Trim()
                : raw[..maxChars].TrimEnd() + "\n[... kısaltıldı ...]";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return string.Empty;
        }
    }
}
