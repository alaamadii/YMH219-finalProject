using System.ComponentModel.DataAnnotations;

namespace ProjectBrainLite.Models;

/// <summary>
/// Represents a single onboarding or technical knowledge entry belonging to a <see cref="Project"/>.
/// </summary>
public class KnowledgeItem : BaseEntity
{
    /// <summary>
    /// Allowed category values defined by the MVP specification.
    /// </summary>
    public static readonly IReadOnlyList<string> AllowedCategories = new[]
    {
        "Kurulum",
        "Mimari",
        "Veritabanı",
        "Diğer"
    };

    /// <summary>
    /// Gets or sets the foreign key referencing the owning <see cref="Project"/>.
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// Gets or sets the required knowledge entry title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the required knowledge category (Kurulum, Mimari, Veritabanı, Diğer).
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the required knowledge content.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the navigation reference to the owning <see cref="Project"/>.
    /// </summary>
    public Project? Project { get; set; }

    /// <summary>
    /// Validates knowledge entry fields and normalizes string values.
    /// </summary>
    /// <exception cref="ValidationException">
    /// Thrown when project reference, title, category, or content is invalid.
    /// </exception>
    public override void Validate()
    {
        Title = Title?.Trim() ?? string.Empty;
        Category = Category?.Trim() ?? string.Empty;
        Content = Content?.Trim() ?? string.Empty;

        if (ProjectId <= 0)
        {
            throw new ValidationException("Geçerli bir proje seçilmelidir.");
        }

        if (string.IsNullOrWhiteSpace(Title))
        {
            throw new ValidationException("Bilgi başlığı boş bırakılamaz.");
        }

        if (string.IsNullOrWhiteSpace(Category) || !IsValidCategory(Category))
        {
            throw new ValidationException("Geçerli bir kategori seçilmelidir (Kurulum, Mimari, Veritabanı, Diğer).");
        }

        if (string.IsNullOrWhiteSpace(Content))
        {
            throw new ValidationException("Bilgi içeriği boş bırakılamaz.");
        }

        EnsureUtcCreatedAt();
    }

    /// <summary>
    /// Determines whether the provided category matches one of <see cref="AllowedCategories"/>.
    /// </summary>
    /// <param name="category">Category name to check.</param>
    /// <returns><see langword="true"/> if the category is valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsValidCategory(string category)
    {
        return AllowedCategories.Contains(category, StringComparer.Ordinal);
    }
}
