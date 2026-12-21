using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;

namespace ProjectBrainLite.Forms;

/// <summary>
/// Centralizes consistent DevExpress colors, typography, button styles, grid appearance, and vector icons.
/// </summary>
internal static class UiTheme
{
    public const string FontFamilyName = "Segoe UI";

    public static readonly Color NavyHeader = Color.FromArgb(30, 58, 95);
    public static readonly Color SidebarBackground = Color.FromArgb(243, 246, 250);
    public static readonly Color NavActiveBackground = Color.FromArgb(219, 234, 254);
    public static readonly Color NavActiveText = Color.FromArgb(29, 78, 216);
    public static readonly Color PrimaryBlue = Color.FromArgb(37, 99, 235);
    public static readonly Color PrimaryBlueHover = Color.FromArgb(29, 78, 216);
    public static readonly Color SurfaceWhite = Color.White;
    public static readonly Color CardBackground = Color.FromArgb(248, 250, 252);
    public static readonly Color ChatBubbleUser = Color.FromArgb(219, 234, 254);
    public static readonly Color ChatBubbleAi = Color.FromArgb(241, 245, 249);
    public static readonly Color BorderSubtle = Color.FromArgb(203, 213, 225);
    public static readonly Color GridHeaderBackground = Color.FromArgb(241, 245, 249);
    public static readonly Color GridRowSelected = Color.FromArgb(219, 234, 254);
    public static readonly Color GridLineColor = Color.FromArgb(226, 232, 240);
    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
    public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
    public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);

    public static SimpleButton CreatePrimaryButton(string name, string text, int width, Image? icon = null)
    {
        var button = new SimpleButton
        {
            Name = name,
            Text = text,
            Width = width,
            Height = 34,
            Margin = new Padding(0, 0, 8, 0),
            PaintStyle = PaintStyles.Light
        };

        button.LookAndFeel.UseDefaultLookAndFeel = false;
        button.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        button.ButtonStyle = BorderStyles.Flat;
        button.Appearance.BackColor = PrimaryBlue;
        button.Appearance.ForeColor = Color.White;
        button.Appearance.BorderColor = PrimaryBlue;
        button.Appearance.Font = new Font(FontFamilyName, 9.5F, FontStyle.Bold);
        button.Appearance.Options.UseBackColor = true;
        button.Appearance.Options.UseForeColor = true;
        button.Appearance.Options.UseBorderColor = true;
        button.Appearance.Options.UseFont = true;

        button.AppearanceHovered.BackColor = PrimaryBlueHover;
        button.AppearanceHovered.ForeColor = Color.White;
        button.AppearanceHovered.BorderColor = PrimaryBlueHover;
        button.AppearanceHovered.Options.UseBackColor = true;
        button.AppearanceHovered.Options.UseForeColor = true;
        button.AppearanceHovered.Options.UseBorderColor = true;

        button.AppearanceDisabled.BackColor = Color.FromArgb(147, 197, 253);
        button.AppearanceDisabled.ForeColor = Color.White;
        button.AppearanceDisabled.BorderColor = Color.FromArgb(147, 197, 253);
        button.AppearanceDisabled.Options.UseBackColor = true;
        button.AppearanceDisabled.Options.UseForeColor = true;
        button.AppearanceDisabled.Options.UseBorderColor = true;

        if (icon is not null)
        {
            button.ImageOptions.Image = icon;
            button.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
            button.ImageOptions.ImageToTextIndent = 6;
        }

        return button;
    }

    public static SimpleButton CreateSecondaryButton(string name, string text, int width, Image? icon = null)
    {
        var button = new SimpleButton
        {
            Name = name,
            Text = text,
            Width = width,
            Height = 34,
            Margin = new Padding(0, 0, 8, 0)
        };

        button.LookAndFeel.UseDefaultLookAndFeel = false;
        button.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        button.ButtonStyle = BorderStyles.Simple;
        button.Appearance.BackColor = SurfaceWhite;
        button.Appearance.ForeColor = TextPrimary;
        button.Appearance.BorderColor = BorderSubtle;
        button.Appearance.Font = new Font(FontFamilyName, 9.5F, FontStyle.Regular);
        button.Appearance.Options.UseBackColor = true;
        button.Appearance.Options.UseForeColor = true;
        button.Appearance.Options.UseBorderColor = true;
        button.Appearance.Options.UseFont = true;

        button.AppearanceHovered.BackColor = GridHeaderBackground;
        button.AppearanceHovered.ForeColor = TextPrimary;
        button.AppearanceHovered.BorderColor = Color.FromArgb(148, 163, 184);
        button.AppearanceHovered.Options.UseBackColor = true;
        button.AppearanceHovered.Options.UseForeColor = true;
        button.AppearanceHovered.Options.UseBorderColor = true;

        button.AppearanceDisabled.BackColor = Color.FromArgb(248, 250, 252);
        button.AppearanceDisabled.ForeColor = Color.FromArgb(148, 163, 184);
        button.AppearanceDisabled.BorderColor = GridLineColor;
        button.AppearanceDisabled.Options.UseBackColor = true;
        button.AppearanceDisabled.Options.UseForeColor = true;
        button.AppearanceDisabled.Options.UseBorderColor = true;

        if (icon is not null)
        {
            button.ImageOptions.Image = icon;
            button.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
            button.ImageOptions.ImageToTextIndent = 6;
        }

        return button;
    }

    public static SimpleButton CreateNavButton(string name, string text, Image icon)
    {
        var button = new SimpleButton
        {
            Name = name,
            Text = text,
            Dock = DockStyle.Top,
            Height = 44,
            Margin = new Padding(0),
            Cursor = Cursors.Hand
        };

        button.LookAndFeel.UseDefaultLookAndFeel = false;
        button.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        button.ButtonStyle = BorderStyles.NoBorder;
        button.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
        button.Appearance.Font = new Font(FontFamilyName, 10F, FontStyle.Regular);
        button.Appearance.Options.UseTextOptions = true;
        button.Appearance.Options.UseFont = true;
        button.Padding = new Padding(12, 0, 8, 0);

        button.ImageOptions.Image = icon;
        button.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        button.ImageOptions.ImageToTextIndent = 10;

        SetNavButtonActive(button, false);
        return button;
    }

    public static void SetNavButtonActive(SimpleButton button, bool active)
    {
        button.Appearance.BackColor = active ? NavActiveBackground : SidebarBackground;
        button.Appearance.ForeColor = active ? NavActiveText : TextPrimary;
        button.Appearance.Font = new Font(FontFamilyName, 10F, active ? FontStyle.Bold : FontStyle.Regular);
        button.Appearance.Options.UseBackColor = true;
        button.Appearance.Options.UseForeColor = true;
        button.Appearance.Options.UseFont = true;

        button.AppearanceHovered.BackColor = active ? NavActiveBackground : Color.FromArgb(226, 232, 240);
        button.AppearanceHovered.ForeColor = active ? NavActiveText : TextPrimary;
        button.AppearanceHovered.Options.UseBackColor = true;
        button.AppearanceHovered.Options.UseForeColor = true;
    }

    public static PanelControl CreateDialogBanner(string title, Image icon)
    {
        var banner = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 48,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(16, 0, 16, 0)
        };
        banner.Appearance.BackColor = NavyHeader;
        banner.Appearance.Options.UseBackColor = true;

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = NavyHeader,
            Padding = new Padding(0, 11, 0, 0)
        };

        var pic = new PictureBox
        {
            Image = icon,
            Size = new Size(22, 22),
            SizeMode = PictureBoxSizeMode.CenterImage,
            Margin = new Padding(0, 2, 10, 0),
            BackColor = Color.Transparent
        };

        var titleLabel = new LabelControl
        {
            Text = title,
            AutoSizeMode = LabelAutoSizeMode.Default
        };
        titleLabel.Appearance.Font = new Font(FontFamilyName, 11.5F, FontStyle.Bold);
        titleLabel.Appearance.ForeColor = Color.White;
        titleLabel.Appearance.Options.UseFont = true;
        titleLabel.Appearance.Options.UseForeColor = true;

        flow.Controls.Add(pic);
        flow.Controls.Add(titleLabel);
        banner.Controls.Add(flow);
        return banner;
    }

    public static PanelControl CreatePageHeader(string title, string subtitle, Image icon)
    {
        var header = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyles.NoBorder,
            Height = 64,
            Margin = new Padding(0, 0, 0, 6)
        };
        header.Appearance.BackColor = SurfaceWhite;
        header.Appearance.Options.UseBackColor = true;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = SurfaceWhite
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));

        var pic = new PictureBox
        {
            Image = icon,
            Size = new Size(28, 28),
            SizeMode = PictureBoxSizeMode.CenterImage,
            Margin = new Padding(0, 4, 0, 0),
            BackColor = Color.Transparent
        };
        layout.Controls.Add(pic, 0, 0);
        layout.SetRowSpan(pic, 2);

        var lblTitle = new LabelControl
        {
            Text = title,
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(2, 0, 0, 0)
        };
        lblTitle.Appearance.Font = new Font(FontFamilyName, 14F, FontStyle.Bold);
        lblTitle.Appearance.ForeColor = TextPrimary;

        var lblSubtitle = new LabelControl
        {
            Text = subtitle,
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(2, 1, 0, 2)
        };
        lblSubtitle.Appearance.Font = new Font(FontFamilyName, 9F, FontStyle.Regular);
        lblSubtitle.Appearance.ForeColor = TextMuted;

        layout.Controls.Add(lblTitle, 1, 0);
        layout.Controls.Add(lblSubtitle, 1, 1);
        header.Controls.Add(layout);
        return header;
    }

    public static PanelControl CreateCardPanel(Color? background = null)
    {
        var card = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyles.Simple,
            Padding = new Padding(14, 10, 14, 10)
        };
        card.Appearance.BackColor = background ?? CardBackground;
        card.Appearance.BorderColor = BorderSubtle;
        card.Appearance.Options.UseBackColor = true;
        card.Appearance.Options.UseBorderColor = true;
        return card;
    }

    public static LabelControl CreateFieldLabel(string text, bool required = false)
    {
        var label = new LabelControl
        {
            AllowHtmlString = true,
            Text = required
                ? $"{text} <color=220,38,38>*</color>"
                : text,
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 6, 8, 6)
        };
        label.Appearance.Font = new Font(FontFamilyName, 9.5F, FontStyle.Bold);
        label.Appearance.ForeColor = TextPrimary;
        return label;
    }

    public static void StyleGridView(GridView view)
    {
        view.OptionsBehavior.Editable = false;
        view.OptionsBehavior.ReadOnly = true;
        view.OptionsDetail.EnableMasterViewMode = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
        view.OptionsView.ColumnAutoWidth = true;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.None;
        view.OptionsCustomization.AllowQuickHideColumns = false;
        view.RowHeight = 32;
        view.ColumnPanelRowHeight = 34;

        view.Appearance.HeaderPanel.BackColor = GridHeaderBackground;
        view.Appearance.HeaderPanel.ForeColor = TextPrimary;
        view.Appearance.HeaderPanel.Font = new Font(FontFamilyName, 9.5F, FontStyle.Bold);
        view.Appearance.HeaderPanel.Options.UseBackColor = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
        view.Appearance.HeaderPanel.Options.UseFont = true;

        view.Appearance.Row.BackColor = SurfaceWhite;
        view.Appearance.Row.ForeColor = TextPrimary;
        view.Appearance.Row.Font = new Font(FontFamilyName, 9.5F, FontStyle.Regular);
        view.Appearance.Row.Options.UseBackColor = true;
        view.Appearance.Row.Options.UseForeColor = true;
        view.Appearance.Row.Options.UseFont = true;

        view.Appearance.FocusedRow.BackColor = GridRowSelected;
        view.Appearance.FocusedRow.ForeColor = TextPrimary;
        view.Appearance.FocusedRow.Options.UseBackColor = true;
        view.Appearance.FocusedRow.Options.UseForeColor = true;

        view.Appearance.HideSelectionRow.BackColor = GridRowSelected;
        view.Appearance.HideSelectionRow.ForeColor = TextPrimary;
        view.Appearance.HideSelectionRow.Options.UseBackColor = true;
        view.Appearance.HideSelectionRow.Options.UseForeColor = true;

        view.Appearance.HorzLine.BackColor = GridLineColor;
        view.Appearance.HorzLine.Options.UseBackColor = true;
    }

    public static Bitmap CreateIcon(string kind, Color color, int size = 16)
    {
        var bmp = new Bitmap(size, size);
        using Graphics g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        float s = size;
        using var pen = new Pen(color, Math.Max(1.4F, s / 10.5F))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        using var brush = new SolidBrush(color);

        switch (kind)
        {
            case "brand":
                g.FillEllipse(brush, s * 0.12F, s * 0.14F, s * 0.76F, s * 0.72F);
                using (var innerPen = new Pen(NavyHeader, Math.Max(1.3F, s / 12F)))
                {
                    g.DrawLine(innerPen, s * 0.50F, s * 0.24F, s * 0.50F, s * 0.76F);
                    g.DrawArc(innerPen, s * 0.25F, s * 0.28F, s * 0.25F, s * 0.44F, 90, 180);
                    g.DrawArc(innerPen, s * 0.50F, s * 0.28F, s * 0.25F, s * 0.44F, 270, 180);
                }
                break;

            case "folder":
                g.DrawPolygon(pen, new[]
                {
                    new PointF(s * 0.12F, s * 0.25F),
                    new PointF(s * 0.42F, s * 0.25F),
                    new PointF(s * 0.52F, s * 0.36F),
                    new PointF(s * 0.88F, s * 0.36F),
                    new PointF(s * 0.88F, s * 0.80F),
                    new PointF(s * 0.12F, s * 0.80F)
                });
                break;

            case "doc":
                g.DrawRectangle(pen, s * 0.20F, s * 0.14F, s * 0.60F, s * 0.72F);
                g.DrawLine(pen, s * 0.34F, s * 0.36F, s * 0.66F, s * 0.36F);
                g.DrawLine(pen, s * 0.34F, s * 0.52F, s * 0.66F, s * 0.52F);
                g.DrawLine(pen, s * 0.34F, s * 0.68F, s * 0.54F, s * 0.68F);
                break;

            case "bot":
                g.DrawLine(pen, s * 0.50F, s * 0.12F, s * 0.50F, s * 0.28F);
                g.FillEllipse(brush, s * 0.43F, s * 0.08F, s * 0.14F, s * 0.14F);
                g.DrawRectangle(pen, s * 0.18F, s * 0.28F, s * 0.64F, s * 0.54F);
                g.FillEllipse(brush, s * 0.32F, s * 0.44F, s * 0.12F, s * 0.12F);
                g.FillEllipse(brush, s * 0.56F, s * 0.44F, s * 0.12F, s * 0.12F);
                g.DrawLine(pen, s * 0.36F, s * 0.68F, s * 0.64F, s * 0.68F);
                break;

            case "bot-badge":
                g.FillEllipse(brush, 1F, 1F, s - 2F, s - 2F);
                using (var whitePen = new Pen(Color.White, 1.8F))
                using (var whiteBrush = new SolidBrush(Color.White))
                {
                    g.DrawLine(whitePen, s * 0.50F, s * 0.20F, s * 0.50F, s * 0.30F);
                    g.DrawRectangle(whitePen, s * 0.25F, s * 0.32F, s * 0.50F, s * 0.42F);
                    g.FillEllipse(whiteBrush, s * 0.35F, s * 0.44F, s * 0.10F, s * 0.10F);
                    g.FillEllipse(whiteBrush, s * 0.55F, s * 0.44F, s * 0.10F, s * 0.10F);
                    g.DrawLine(whitePen, s * 0.39F, s * 0.63F, s * 0.61F, s * 0.63F);
                }
                break;

            case "user-badge":
                g.FillEllipse(new SolidBrush(Color.FromArgb(226, 232, 240)), 1F, 1F, s - 2F, s - 2F);
                g.FillEllipse(brush, s * 0.36F, s * 0.24F, s * 0.28F, s * 0.28F);
                g.FillPie(brush, s * 0.22F, s * 0.54F, s * 0.56F, s * 0.44F, 180, 180);
                break;

            case "plus":
                g.DrawLine(pen, s * 0.50F, s * 0.20F, s * 0.50F, s * 0.80F);
                g.DrawLine(pen, s * 0.20F, s * 0.50F, s * 0.80F, s * 0.50F);
                break;

            case "edit":
                g.DrawLine(pen, s * 0.22F, s * 0.78F, s * 0.72F, s * 0.28F);
                g.DrawLine(pen, s * 0.64F, s * 0.20F, s * 0.80F, s * 0.36F);
                g.DrawLine(pen, s * 0.18F, s * 0.82F, s * 0.34F, s * 0.76F);
                break;

            case "trash":
                g.DrawLine(pen, s * 0.20F, s * 0.28F, s * 0.80F, s * 0.28F);
                g.DrawLine(pen, s * 0.38F, s * 0.18F, s * 0.62F, s * 0.18F);
                g.DrawRectangle(pen, s * 0.28F, s * 0.28F, s * 0.44F, s * 0.54F);
                g.DrawLine(pen, s * 0.44F, s * 0.42F, s * 0.44F, s * 0.68F);
                g.DrawLine(pen, s * 0.56F, s * 0.42F, s * 0.56F, s * 0.68F);
                break;

            case "pdf":
                g.DrawRectangle(pen, s * 0.20F, s * 0.14F, s * 0.60F, s * 0.72F);
                g.DrawLine(pen, s * 0.32F, s * 0.40F, s * 0.68F, s * 0.40F);
                g.DrawLine(pen, s * 0.32F, s * 0.58F, s * 0.62F, s * 0.58F);
                break;

            case "save":
                g.DrawRectangle(pen, s * 0.18F, s * 0.18F, s * 0.64F, s * 0.64F);
                g.DrawRectangle(pen, s * 0.32F, s * 0.18F, s * 0.36F, s * 0.24F);
                g.DrawRectangle(pen, s * 0.30F, s * 0.54F, s * 0.40F, s * 0.28F);
                break;

            case "send":
                g.DrawPolygon(pen, new[]
                {
                    new PointF(s * 0.14F, s * 0.48F),
                    new PointF(s * 0.86F, s * 0.18F),
                    new PointF(s * 0.60F, s * 0.84F),
                    new PointF(s * 0.46F, s * 0.56F)
                });
                break;

            case "refresh":
                g.DrawArc(pen, s * 0.20F, s * 0.20F, s * 0.60F, s * 0.60F, 35, 290);
                g.DrawLine(pen, s * 0.68F, s * 0.18F, s * 0.82F, s * 0.32F);
                g.DrawLine(pen, s * 0.82F, s * 0.32F, s * 0.64F, s * 0.36F);
                break;
        }

        return bmp;
    }
}
