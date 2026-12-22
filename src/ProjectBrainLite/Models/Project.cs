using System.ComponentModel.DataAnnotations;

namespace ProjectBrainLite.Models;

/// <summary>
/// Represents a software project tracked in the knowledge base.
/// </summary>
public class Project : BaseEntity
{
    /// <summary>
    /// Gets or sets the required project name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the optional project description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the technologies used in the project.
    /// </summary>
    public string Technologies { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the optional HTTP or HTTPS GitHub repository URL.
    /// </summary>
    public string? GitHubUrl { get; set; }

    /// <summary>
    /// Gets or sets the optional local folder or file path on the developer's computer.
    /// </summary>
    public string? LocalPath { get; set; }

    /// <summary>
    /// Gets or sets the knowledge items belonging to this project.
    /// </summary>
    public List<KnowledgeItem> KnowledgeItems { get; set; } = new();

    /// <summary>
    /// Validates project fields and normalizes string values.
    /// </summary>
    /// <exception cref="ValidationException">
    /// Thrown when <see cref="Name"/> is empty or <see cref="GitHubUrl"/> is not a valid HTTP(S) URL.
    /// </exception>
    public override void Validate()
    {
        Name = Name?.Trim() ?? string.Empty;
        Description = Description?.Trim() ?? string.Empty;
        Technologies = Technologies?.Trim() ?? string.Empty;
        GitHubUrl = string.IsNullOrWhiteSpace(GitHubUrl) ? null : GitHubUrl.Trim();
        LocalPath = string.IsNullOrWhiteSpace(LocalPath) ? null : LocalPath.Trim();

        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new ValidationException("Proje adı boş bırakılamaz.");
        }

        if (GitHubUrl is not null && !IsValidHttpUrl(GitHubUrl))
        {
            throw new ValidationException("GitHub URL geçerli bir HTTP veya HTTPS adresi olmalıdır.");
        }

        EnsureUtcCreatedAt();
    }

    /// <summary>
    /// Checks whether a URL is a valid absolute HTTP or HTTPS address.
    /// </summary>
    /// <param name="url">The URL string to validate.</param>
    /// <returns><see langword="true"/> if the URL is a valid HTTP or HTTPS address; otherwise, <see langword="false"/>.</returns>
    public static bool IsValidHttpUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
        {
            return false;
        }

        return (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && !string.IsNullOrWhiteSpace(uri.Host);
    }
}
