using System.IO;
using System.Text;
using ProjectBrainLite.Models;
using ProjectBrainLite.Services;

namespace ProjectBrainLite.Tests;

/// <summary>
/// Verification tests for DevExpress XtraReports PDF generation in <see cref="PdfService"/>.
/// </summary>
public class PdfServiceTests : IDisposable
{
    private readonly string _tempDirectory;

    /// <summary>
    /// Creates an isolated temporary directory for PDF output files.
    /// </summary>
    public PdfServiceTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "ProjectBrainLitePdfTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDirectory);
    }

    /// <summary>
    /// Deletes temporary PDF output files after each test.
    /// </summary>
    public void Dispose()
    {
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void ExportProjectToPdf_WithTurkishCharactersAndKnowledge_CreatesValidPdf()
    {
        var service = new PdfService();
        var project = new Project
        {
            Id = 1,
            Name = "Project Brain Lite — Öğrenci Oryantasyon Sistemi",
            Description = "Türkçe karakter doğrulaması: ğ Ğ ü Ü ş Ş ı İ ö Ö ç Ç.",
            Technologies = "C#, .NET 10, WinForms, DevExpress XtraReports, EF Core, SQLite",
            GitHubUrl = "https://github.com/alaamadii/YMH219-finalProject",
            CreatedAt = DateTime.UtcNow
        };
        var items = new List<KnowledgeItem>
        {
            new()
            {
                Id = 1,
                ProjectId = 1,
                Title = "Geliştirme Ortamı Kurulumu",
                Category = "Kurulum",
                Content = "Çalıştırmak için dotnet build ve dotnet test komutlarını kullanın.",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = 2,
                ProjectId = 1,
                Title = "Veritabanı Şeması ve İlişkiler",
                Category = "Veritabanı",
                Content = "Projects ve KnowledgeItems tabloları bire-çok ilişkilidir ve kademeli silme içerir.",
                CreatedAt = DateTime.UtcNow
            }
        };

        string pdfPath = Path.Combine(_tempDirectory, "turkce-rapor.pdf");
        service.ExportProjectToPdf(project, items, pdfPath);

        Assert.True(File.Exists(pdfPath));
        byte[] bytes = File.ReadAllBytes(pdfPath);
        Assert.True(bytes.Length > 2000, $"Expected non-trivial PDF size, got {bytes.Length} bytes.");
        string header = Encoding.ASCII.GetString(bytes, 0, 5);
        Assert.Equal("%PDF-", header);
    }

    [Fact]
    public void ExportProjectToPdf_WithNoKnowledgeItems_CreatesValidPdf()
    {
        var service = new PdfService();
        var project = new Project
        {
            Id = 2,
            Name = "Boş Bilgi Projesi",
            Description = "Henüz bilgi eklenmemiş proje.",
            Technologies = "C#",
            CreatedAt = DateTime.UtcNow
        };

        string pdfPath = Path.Combine(_tempDirectory, "bos-bilgi.pdf");
        service.ExportProjectToPdf(project, new List<KnowledgeItem>(), pdfPath);

        Assert.True(File.Exists(pdfPath));
        byte[] bytes = File.ReadAllBytes(pdfPath);
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(bytes, 0, 5));
    }

    [Fact]
    public void ExportProjectToPdf_EmptyPath_ThrowsArgumentException()
    {
        var service = new PdfService();
        var project = new Project { Id = 1, Name = "Test" };

        Assert.Throws<ArgumentException>(() =>
            service.ExportProjectToPdf(project, new List<KnowledgeItem>(), "   "));
    }
}
