using System.Drawing;
using System.Globalization;
using System.IO;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using ProjectBrainLite.Models;

namespace ProjectBrainLite.Services;

/// <summary>
/// Generates readable Turkish PDF project reports using DevExpress XtraReports.
/// </summary>
public class PdfService
{
    private const string ReportFontName = "Segoe UI";
    private const float ContentWidth = 710F;

    /// <summary>
    /// Exports the selected <see cref="Project"/> and its <see cref="KnowledgeItem"/> records to a PDF file.
    /// </summary>
    /// <param name="project">The project to export.</param>
    /// <param name="knowledgeItems">Knowledge items belonging to <paramref name="project"/>.</param>
    /// <param name="filePath">Target PDF file path.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when PDF generation or file writing fails.</exception>
    public void ExportProjectToPdf(Project project, List<KnowledgeItem> knowledgeItems, string filePath)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(knowledgeItems);

        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("PDF dosya yolu boş bırakılamaz.", nameof(filePath));
        }

        List<KnowledgeItem> scopedItems = knowledgeItems
            .Where(item => item.ProjectId == project.Id)
            .OrderBy(item => item.Category, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(item => item.Id)
            .ToList();

        try
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using XtraReport report = BuildProjectReport(project, scopedItems);
            var exportOptions = new PdfExportOptions
            {
                Compressed = true,
                ShowPrintDialogOnOpen = false
            };

            report.ExportToPdf(filePath, exportOptions);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new InvalidOperationException(
                "PDF dosyası belirtilen konuma yazılamadı. Dosyanın başka bir programda açık olmadığından ve yazma izniniz bulunduğundan emin olun.",
                ex);
        }
        catch (Exception ex) when (ex is not ArgumentException)
        {
            throw new InvalidOperationException(
                $"PDF raporu oluşturulurken bir hata oluştu: {ex.Message}",
                ex);
        }
    }

    /// <summary>
    /// Builds a DevExpress <see cref="XtraReport"/> representing the project overview and knowledge entries.
    /// </summary>
    /// <param name="project">The project metadata to display.</param>
    /// <param name="knowledgeItems">The project's knowledge entries.</param>
    /// <returns>A configured <see cref="XtraReport"/> instance.</returns>
    public XtraReport BuildProjectReport(Project project, List<KnowledgeItem> knowledgeItems)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(knowledgeItems);

        var report = new XtraReport
        {
            PaperKind = DXPaperKind.A4,
            Margins = new DXMargins(58, 58, 55, 55),
            Font = new DXFont(ReportFontName, 10F)
        };

        var headerBand = new ReportHeaderBand { HeightF = 240F };
        var detailBand = new DetailBand { HeightF = 92F };
        var footerBand = new PageFooterBand { HeightF = 32F };

        float y = 0F;

        headerBand.Controls.Add(CreateLabel(
            "Project Brain Lite — Yazılım Projesi Bilgi Raporu",
            0F, y, ContentWidth, 20F,
            new DXFont(ReportFontName, 9.5F, DXFontStyle.Bold),
            Color.FromArgb(75, 85, 99)));
        y += 24F;

        headerBand.Controls.Add(CreateLabel(
            project.Name,
            0F, y, ContentWidth, 34F,
            new DXFont(ReportFontName, 18F, DXFontStyle.Bold),
            Color.FromArgb(17, 24, 39)));
        y += 40F;

        headerBand.Controls.Add(new XRLine
        {
            LocationF = new PointF(0F, y),
            SizeF = new SizeF(ContentWidth, 2F),
            ForeColor = Color.FromArgb(37, 99, 235)
        });
        y += 12F;

        XRTable metadataTable = BuildMetadataTable(project, y);
        headerBand.Controls.Add(metadataTable);
        y += metadataTable.HeightF + 16F;

        headerBand.Controls.Add(CreateLabel(
            $"Proje Bilgi Kayıtları ({knowledgeItems.Count} kayıt)",
            0F, y, ContentWidth, 26F,
            new DXFont(ReportFontName, 13F, DXFontStyle.Bold),
            Color.FromArgb(17, 24, 39)));
        y += 30F;

        headerBand.Controls.Add(new XRLine
        {
            LocationF = new PointF(0F, y),
            SizeF = new SizeF(ContentWidth, 2F),
            ForeColor = Color.FromArgb(209, 213, 219)
        });
        y += 10F;

        if (knowledgeItems.Count == 0)
        {
            headerBand.Controls.Add(CreateLabel(
                "Bu proje için kayıtlı bilgi öğesi bulunmamaktadır.",
                0F, y, ContentWidth, 24F,
                new DXFont(ReportFontName, 10F, DXFontStyle.Italic),
                Color.FromArgb(107, 114, 128)));
            y += 30F;

            detailBand.Visible = false;
        }
        else
        {
            List<KnowledgeReportRow> rows = knowledgeItems.Select(item => new KnowledgeReportRow
            {
                Title = item.Title,
                Meta = $"Kategori: {item.Category}   |   Oluşturulma (UTC): {item.CreatedAt.ToUniversalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)}",
                Content = item.Content
            }).ToList();

            report.DataSource = rows;

            var titleLabel = CreateLabel(
                string.Empty,
                0F, 6F, ContentWidth, 22F,
                new DXFont(ReportFontName, 11.5F, DXFontStyle.Bold),
                Color.FromArgb(17, 24, 39));
            titleLabel.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[Title]"));

            var metaLabel = CreateLabel(
                string.Empty,
                0F, 28F, ContentWidth, 18F,
                new DXFont(ReportFontName, 8.8F, DXFontStyle.Regular),
                Color.FromArgb(75, 85, 99));
            metaLabel.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[Meta]"));

            var contentLabel = CreateLabel(
                string.Empty,
                0F, 50F, ContentWidth, 24F,
                new DXFont(ReportFontName, 10F, DXFontStyle.Regular),
                Color.FromArgb(31, 41, 55));
            contentLabel.Multiline = true;
            contentLabel.CanGrow = true;
            contentLabel.WordWrap = true;
            contentLabel.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[Content]"));

            var divider = new XRLine
            {
                LocationF = new PointF(0F, 82F),
                SizeF = new SizeF(ContentWidth, 2F),
                ForeColor = Color.FromArgb(229, 231, 235)
            };

            detailBand.Controls.AddRange(new XRControl[] { titleLabel, metaLabel, contentLabel, divider });
            detailBand.KeepTogether = true;
        }

        headerBand.HeightF = y + 4F;

        footerBand.Controls.Add(new XRLine
        {
            LocationF = new PointF(0F, 0F),
            SizeF = new SizeF(ContentWidth, 2F),
            ForeColor = Color.FromArgb(229, 231, 235)
        });

        footerBand.Controls.Add(CreateLabel(
            "Project Brain Lite — Yerel Proje Bilgi Tabanı",
            0F, 8F, 450F, 20F,
            new DXFont(ReportFontName, 8.5F, DXFontStyle.Regular),
            Color.FromArgb(107, 114, 128)));

        var pageInfo = new XRPageInfo
        {
            LocationF = new PointF(460F, 8F),
            SizeF = new SizeF(ContentWidth - 460F, 20F),
            Font = new DXFont(ReportFontName, 8.5F, DXFontStyle.Regular),
            ForeColor = Color.FromArgb(107, 114, 128),
            TextAlignment = TextAlignment.TopRight,
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}"
        };
        footerBand.Controls.Add(pageInfo);

        report.Bands.AddRange(new Band[] { headerBand, detailBand, footerBand });
        return report;
    }

    private static XRTable BuildMetadataTable(Project project, float topY)
    {
        var rows = new (string Label, string Value)[]
        {
            ("Açıklama", FallbackText(project.Description)),
            ("Teknolojiler", FallbackText(project.Technologies)),
            ("GitHub URL", FallbackText(project.GitHubUrl)),
            ("Yerel Konum", FallbackText(project.LocalPath)),
            ("Oluşturulma (UTC)", project.CreatedAt.ToUniversalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)),
            ("Rapor Tarihi (UTC)", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture))
        };

        var table = new XRTable
        {
            LocationF = new PointF(0F, topY),
            SizeF = new SizeF(ContentWidth, rows.Length * 24F),
            Borders = BorderSide.None
        };

        table.BeginInit();
        foreach ((string label, string value) in rows)
        {
            var row = new XRTableRow { HeightF = 24F };
            var keyCell = new XRTableCell
            {
                Text = $"{label}:",
                WidthF = 150F,
                Font = new DXFont(ReportFontName, 9.8F, DXFontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                Padding = new PaddingInfo(0, 6, 3, 3)
            };
            var valueCell = new XRTableCell
            {
                Text = value,
                WidthF = ContentWidth - 150F,
                Font = new DXFont(ReportFontName, 9.8F, DXFontStyle.Regular),
                ForeColor = Color.FromArgb(31, 41, 55),
                Multiline = true,
                CanGrow = true,
                WordWrap = true,
                Padding = new PaddingInfo(4, 0, 3, 3)
            };
            row.Cells.AddRange(new[] { keyCell, valueCell });
            table.Rows.Add(row);
        }
        table.EndInit();
        return table;
    }

    private static XRLabel CreateLabel(
        string text,
        float x,
        float y,
        float width,
        float height,
        DXFont font,
        Color foreColor)
    {
        return new XRLabel
        {
            Text = text,
            LocationF = new PointF(x, y),
            SizeF = new SizeF(width, height),
            Font = font,
            ForeColor = foreColor,
            Multiline = true,
            CanGrow = true,
            WordWrap = true
        };
    }

    private static string FallbackText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? "Belirtilmemiş" : value.Trim();
    }

    private sealed class KnowledgeReportRow
    {
        public string Title { get; set; } = string.Empty;
        public string Meta { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
