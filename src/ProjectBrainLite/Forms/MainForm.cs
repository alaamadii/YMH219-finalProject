using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using ProjectBrainLite.Data;
using ProjectBrainLite.Models;
using ProjectBrainLite.Services;

namespace ProjectBrainLite.Forms;

/// <summary>
/// Main DevExpress desktop window for Project Brain Lite with sidebar navigation over Projeler, Proje Bilgileri, and AI Asistan tabs.
/// </summary>
public class MainForm : XtraForm
{
    private readonly IRepository<Project> _projectRepository;
    private readonly IRepository<KnowledgeItem> _knowledgeRepository;
    private readonly IAiService _aiService;
    private readonly PdfService _pdfService;

    private List<Project> _projects = new();
    private List<KnowledgeItem> _knowledgeItems = new();
    private List<string> _availableModels = new();
    private bool _isUpdatingProjectSelectors;
    private bool _isUpdatingModels;
    private bool _isAiBusy;
    private int _aiRequestVersion;
    private CancellationTokenSource? _aiRequestCts;

    // Navigation & tabs
    private readonly SimpleButton _navProjectsButton;
    private readonly SimpleButton _navKnowledgeButton;
    private readonly SimpleButton _navAiButton;
    private readonly Panel _navProjectsAccent;
    private readonly Panel _navKnowledgeAccent;
    private readonly Panel _navAiAccent;
    private readonly XtraTabControl _tabControl;
    private readonly XtraTabPage _projectsTab;
    private readonly XtraTabPage _knowledgeTab;
    private readonly XtraTabPage _aiTab;

    // Projeler tab controls
    private readonly GridControl _projectsGrid;
    private readonly GridView _projectsGridView;
    private readonly SimpleButton _addProjectButton;
    private readonly SimpleButton _editProjectButton;
    private readonly SimpleButton _deleteProjectButton;
    private readonly SimpleButton _exportPdfButton;
    private readonly LabelControl _detailNameValue;
    private readonly LabelControl _detailDescriptionValue;
    private readonly LabelControl _detailTechnologiesValue;
    private readonly HyperlinkLabelControl _detailGitHubLink;
    private readonly LabelControl _detailLocalPathValue;
    private readonly LabelControl _projectsStatusLabel;

    // Proje Bilgileri tab controls
    private readonly LookUpEdit _knowledgeProjectLookUp;
    private readonly GridControl _knowledgeGrid;
    private readonly GridView _knowledgeGridView;
    private readonly SimpleButton _addKnowledgeButton;
    private readonly SimpleButton _editKnowledgeButton;
    private readonly SimpleButton _deleteKnowledgeButton;
    private readonly SimpleButton _importFolderDocsButton;
    private readonly LabelControl _knowledgePreviewTitle;
    private readonly MemoEdit _knowledgePreviewContent;
    private readonly LabelControl _knowledgeStatusLabel;

    // AI Asistan tab controls
    private readonly LookUpEdit _aiProjectLookUp;
    private readonly ComboBoxEdit _aiModelComboBox;
    private readonly SimpleButton _refreshModelsButton;
    private readonly PanelControl _aiQuestionBubbleHost;
    private readonly LabelControl _aiQuestionBubbleLabel;
    private readonly MemoEdit _aiQuestionMemo;
    private readonly SimpleButton _askAiButton;
    private readonly MarqueeProgressBarControl _aiLoadingIndicator;
    private readonly MemoEdit _aiAnswerMemo;
    private readonly LabelControl _aiStatusLabel;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainForm"/> class.
    /// </summary>
    /// <param name="projectRepository">Optional project repository override; defaults to SQLite repository.</param>
    /// <param name="knowledgeRepository">Optional knowledge repository override; defaults to SQLite repository.</param>
    /// <param name="aiService">Optional AI service override; defaults to local Ollama service.</param>
    /// <param name="pdfService">Optional PDF export service override; defaults to DevExpress XtraReports service.</param>
    public MainForm(
        IRepository<Project>? projectRepository = null,
        IRepository<KnowledgeItem>? knowledgeRepository = null,
        IAiService? aiService = null,
        PdfService? pdfService = null)
    {
        _projectRepository = projectRepository ?? new Repository<Project>();
        _knowledgeRepository = knowledgeRepository ?? new Repository<KnowledgeItem>();
        _aiService = aiService ?? GeminiAiService.CreateDefaultService();
        _pdfService = pdfService ?? new PdfService();

        Text = "Project Brain Lite — Proje Bilgi ve Geliştirici Oryantasyon Sistemi";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1060, 680);
        MinimumSize = new Size(900, 580);
        BackColor = UiTheme.SurfaceWhite;

        // Sidebar navigation controls
        _navProjectsButton = UiTheme.CreateNavButton("btnNavProjects", "Projeler", UiTheme.CreateIcon("folder", UiTheme.NavActiveText, 17));
        _navKnowledgeButton = UiTheme.CreateNavButton("btnNavKnowledge", "Proje Bilgileri", UiTheme.CreateIcon("doc", UiTheme.TextSecondary, 17));
        _navAiButton = UiTheme.CreateNavButton("btnNavAi", "AI Asistan", UiTheme.CreateIcon("bot", UiTheme.TextSecondary, 17));
        _navProjectsAccent = CreateNavAccentBar();
        _navKnowledgeAccent = CreateNavAccentBar();
        _navAiAccent = CreateNavAccentBar();

        // TabControl with 3 tabs per SPEC
        _tabControl = new XtraTabControl
        {
            Name = "tabMain",
            Dock = DockStyle.Fill,
            ShowTabHeader = DefaultBoolean.False,
            BorderStyle = BorderStyles.NoBorder,
            BorderStylePage = BorderStyles.NoBorder
        };
        _tabControl.Appearance.BackColor = UiTheme.SurfaceWhite;
        _tabControl.Appearance.Options.UseBackColor = true;

        _projectsTab = new XtraTabPage { Name = "tabProjects", Text = "Projeler" };
        _knowledgeTab = new XtraTabPage { Name = "tabKnowledge", Text = "Proje Bilgileri" };
        _aiTab = new XtraTabPage { Name = "tabAiAssistant", Text = "AI Asistan" };

        // Projeler tab controls
        _projectsGrid = new GridControl { Name = "gridProjects", Dock = DockStyle.Fill };
        _projectsGridView = new GridView(_projectsGrid) { Name = "viewProjects" };
        _projectsGrid.MainView = _projectsGridView;
        _addProjectButton = UiTheme.CreatePrimaryButton("btnNewProject", "Yeni Proje", 118, UiTheme.CreateIcon("plus", Color.White, 14));
        _editProjectButton = UiTheme.CreateSecondaryButton("btnEditProject", "Düzenle", 104, UiTheme.CreateIcon("edit", UiTheme.TextSecondary, 14));
        _deleteProjectButton = UiTheme.CreateSecondaryButton("btnDeleteProject", "Sil", 84, UiTheme.CreateIcon("trash", UiTheme.TextSecondary, 14));
        _exportPdfButton = UiTheme.CreateSecondaryButton("btnExportPdf", "PDF Olarak Kaydet", 156, UiTheme.CreateIcon("pdf", UiTheme.TextSecondary, 14));
        _exportPdfButton.Margin = new Padding(0);
        _detailNameValue = CreateDetailValueLabel("lblDetailName");
        _detailDescriptionValue = CreateDetailValueLabel("lblDetailDescription");
        _detailTechnologiesValue = CreateDetailValueLabel("lblDetailTechnologies");
        _detailGitHubLink = new HyperlinkLabelControl
        {
            Name = "lnkDetailGitHub",
            AutoSizeMode = LabelAutoSizeMode.Default,
            Text = "—",
            Margin = new Padding(0, 2, 0, 2)
        };
        _detailGitHubLink.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F, FontStyle.Regular);
        _detailGitHubLink.HyperlinkClick += OnGitHubLinkClick;
        _detailLocalPathValue = CreateDetailValueLabel("lblDetailLocalPath");
        _projectsStatusLabel = CreateStatusLabel("lblProjectsStatus");

        // Proje Bilgileri tab controls
        _knowledgeProjectLookUp = CreateProjectLookUp("lkpKnowledgeProject");
        _knowledgeGrid = new GridControl { Name = "gridKnowledge", Dock = DockStyle.Fill };
        _knowledgeGridView = new GridView(_knowledgeGrid) { Name = "viewKnowledge" };
        _knowledgeGrid.MainView = _knowledgeGridView;
        _addKnowledgeButton = UiTheme.CreatePrimaryButton("btnAddKnowledge", "Bilgi Ekle", 116, UiTheme.CreateIcon("plus", Color.White, 14));
        _editKnowledgeButton = UiTheme.CreateSecondaryButton("btnEditKnowledge", "Düzenle", 104, UiTheme.CreateIcon("edit", UiTheme.TextSecondary, 14));
        _deleteKnowledgeButton = UiTheme.CreateSecondaryButton("btnDeleteKnowledge", "Sil", 84, UiTheme.CreateIcon("trash", UiTheme.TextSecondary, 14));
        _importFolderDocsButton = UiTheme.CreateSecondaryButton("btnImportFolderDocs", "Klasörden Tara", 142, UiTheme.CreateIcon("folder", UiTheme.TextSecondary, 14));
        _knowledgePreviewTitle = new LabelControl
        {
            Name = "lblKnowledgePreviewTitle",
            Text = "Bilgi Önizlemesi",
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 0, 0, 6)
        };
        _knowledgePreviewTitle.Appearance.Font = new Font(UiTheme.FontFamilyName, 11F, FontStyle.Bold);
        _knowledgePreviewTitle.Appearance.ForeColor = UiTheme.TextPrimary;
        _knowledgePreviewContent = new MemoEdit
        {
            Name = "memoKnowledgePreview",
            Dock = DockStyle.Fill
        };
        _knowledgePreviewContent.Properties.ReadOnly = true;
        _knowledgePreviewContent.Properties.BorderStyle = BorderStyles.NoBorder;
        _knowledgePreviewContent.Properties.Appearance.BackColor = UiTheme.CardBackground;
        _knowledgePreviewContent.Properties.Appearance.ForeColor = UiTheme.TextPrimary;
        _knowledgePreviewContent.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        _knowledgePreviewContent.Properties.Appearance.Options.UseBackColor = true;
        _knowledgePreviewContent.Properties.Appearance.Options.UseForeColor = true;
        _knowledgePreviewContent.Properties.Appearance.Options.UseFont = true;
        _knowledgeStatusLabel = CreateStatusLabel("lblKnowledgeStatus");

        // AI Asistan tab controls
        _aiProjectLookUp = CreateProjectLookUp("lkpAiProject");
        _aiModelComboBox = new ComboBoxEdit { Name = "cmbAiModel" };
        _refreshModelsButton = UiTheme.CreateSecondaryButton("btnRefreshModels", "", 36, UiTheme.CreateIcon("refresh", UiTheme.TextSecondary, 15));
        _refreshModelsButton.Height = 30;
        _refreshModelsButton.Margin = new Padding(0);
        _refreshModelsButton.ToolTip = "Kullanılabilir AI modellerini yenile";
        _refreshModelsButton.ImageOptions.ImageToTextAlignment = ImageAlignToText.None;
        _refreshModelsButton.ImageOptions.Location = ImageLocation.MiddleCenter;

        _aiQuestionBubbleHost = new PanelControl
        {
            Name = "pnlAiQuestionBubble",
            Dock = DockStyle.Top,
            Height = 56,
            BorderStyle = BorderStyles.NoBorder,
            Visible = false,
            Padding = new Padding(0, 0, 0, 10)
        };
        _aiQuestionBubbleHost.Appearance.BackColor = UiTheme.SurfaceWhite;
        _aiQuestionBubbleHost.Appearance.Options.UseBackColor = true;

        _aiQuestionBubbleLabel = new LabelControl
        {
            Name = "lblAiAskedQuestion",
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 8, 12, 8)
        };
        _aiQuestionBubbleLabel.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F, FontStyle.Regular);
        _aiQuestionBubbleLabel.Appearance.ForeColor = UiTheme.TextPrimary;
        _aiQuestionBubbleLabel.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        _aiQuestionMemo = new MemoEdit
        {
            Name = "memoAiQuestion",
            Dock = DockStyle.Fill
        };
        _askAiButton = UiTheme.CreatePrimaryButton("btnAskAi", "Soru Sor", 122, UiTheme.CreateIcon("send", Color.White, 15));
        _askAiButton.Height = 40;
        _askAiButton.Margin = new Padding(10, 0, 0, 0);

        _aiLoadingIndicator = new MarqueeProgressBarControl
        {
            Name = "prgAiLoading",
            Dock = DockStyle.Top,
            Height = 14,
            Visible = false,
            Margin = new Padding(0, 0, 0, 6)
        };
        _aiLoadingIndicator.Properties.Stopped = true;

        _aiAnswerMemo = new MemoEdit
        {
            Name = "memoAiAnswer",
            Dock = DockStyle.Fill
        };
        _aiStatusLabel = CreateStatusLabel("lblAiStatus");

        BuildProjectsTab();
        BuildKnowledgeTab();
        BuildAiTab();

        _tabControl.TabPages.AddRange(new[] { _projectsTab, _knowledgeTab, _aiTab });
        _tabControl.SelectedPageChanged += (_, _) => SyncSidebarSelection();

        BuildShellLayout();
        SyncSidebarSelection();

        Load += OnMainFormLoad;
        FormClosing += OnMainFormClosing;
    }

    /// <summary>
    /// Reloads all projects from the database and refreshes grids, detail cards, and project selectors across all tabs.
    /// </summary>
    /// <param name="preferredProjectId">Optional project identifier to focus after reload.</param>
    public void RefreshProjects(int? preferredProjectId = null)
    {
        int? previousKnowledgeProjectId = GetSelectedProjectId(_knowledgeProjectLookUp);
        int? previousAiProjectId = GetSelectedProjectId(_aiProjectLookUp);
        int? previousGridProjectId = GetSelectedProject()?.Id;

        try
        {
            _projects = _projectRepository.GetAll();
        }
        catch (Exception ex)
        {
            ShowError("Projeler yüklenirken bir hata oluştu.", ex);
            _projects = new List<Project>();
        }

        _projectsGrid.DataSource = null;
        _projectsGrid.DataSource = _projects;
        _projectsGrid.ForceInitialize();

        int? targetGridId = preferredProjectId ?? previousGridProjectId;
        SelectProjectRowInGrid(targetGridId);

        _isUpdatingProjectSelectors = true;
        try
        {
            BindProjectSelector(_knowledgeProjectLookUp, preferredProjectId ?? previousKnowledgeProjectId);
            BindProjectSelector(_aiProjectLookUp, previousAiProjectId);
        }
        finally
        {
            _isUpdatingProjectSelectors = false;
        }

        int? currentAiProjectId = GetSelectedProjectId(_aiProjectLookUp);
        if (currentAiProjectId != previousAiProjectId)
        {
            CancelPendingAiRequest();
            ClearAiConversationDisplay();
        }

        RefreshKnowledgeForSelectedProject();
        UpdateProjectsState();
        UpdateAiState();
    }

    /// <summary>
    /// Reloads knowledge entries belonging only to the currently selected project in the Proje Bilgileri tab.
    /// </summary>
    /// <param name="preferredKnowledgeId">Optional knowledge identifier to select after reload.</param>
    public void RefreshKnowledgeForSelectedProject(int? preferredKnowledgeId = null)
    {
        int? selectedProjectId = GetSelectedProjectId(_knowledgeProjectLookUp);

        _knowledgeItems = new List<KnowledgeItem>();
        _knowledgeGrid.DataSource = null;

        if (selectedProjectId is int projectId)
        {
            try
            {
                _knowledgeItems = _knowledgeRepository.Find(k => k.ProjectId == projectId);
            }
            catch (Exception ex)
            {
                ShowError("Proje bilgileri yüklenirken bir hata oluştu.", ex);
                _knowledgeItems = new List<KnowledgeItem>();
            }
        }

        _knowledgeGrid.DataSource = _knowledgeItems;
        _knowledgeGrid.ForceInitialize();
        SelectKnowledgeRowInGrid(preferredKnowledgeId);
        UpdateKnowledgeState();
    }

    /// <summary>
    /// Queries the active AI service for available models and populates the model selector without blocking the UI.
    /// </summary>
    public async Task RefreshAvailableModelsAsync()
    {
        string providerName = _aiService is GeminiAiService ? "Gemini" : "Ollama";
        _refreshModelsButton.Enabled = false;
        _aiStatusLabel.Text = $"{providerName} modelleri kontrol ediliyor...";

        try
        {
            List<string> models = await _aiService.GetAvailableModelsAsync();
            if (IsDisposed)
            {
                return;
            }

            _availableModels = models;
            PopulateModelSelector(models);

            if (models.Count == 0)
            {
                _aiStatusLabel.Text = $"{providerName} erişilebilir ancak kullanılabilir model bulunamadı.";
            }
            else
            {
                _aiStatusLabel.Text = $"{providerName} hazır ({models.Count} model algılandı) — Seçili model: {_aiService.SelectedModel}";
            }
        }
        catch (Exception ex)
        {
            if (IsDisposed)
            {
                return;
            }

            _availableModels = new List<string>();
            PopulateModelSelector(_availableModels);
            _aiStatusLabel.Text = ex.Message;
        }
        finally
        {
            if (!IsDisposed)
            {
                _refreshModelsButton.Enabled = true;
                UpdateAiState();
            }
        }
    }

    /// <summary>
    /// Sends the current question for the selected project to the AI service and displays the response safely.
    /// </summary>
    public async Task AskCurrentQuestionAsync()
    {
        Project? selectedProject = GetSelectedProjectFromSelector(_aiProjectLookUp);
        if (selectedProject is null)
        {
            ShowWarning("Soru sormak için önce bir proje seçmelisiniz.");
            return;
        }

        string question = _aiQuestionMemo.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(question))
        {
            ShowWarning("Lütfen bir soru yazın.");
            _aiQuestionMemo.Focus();
            return;
        }

        string? selectedModel = _aiModelComboBox.EditValue?.ToString();
        if (!string.IsNullOrWhiteSpace(selectedModel))
        {
            _aiService.SelectedModel = selectedModel;
        }

        List<KnowledgeItem> projectKnowledge;
        try
        {
            projectKnowledge = _knowledgeRepository.Find(k => k.ProjectId == selectedProject.Id);
        }
        catch (Exception ex)
        {
            ShowError("Proje bilgileri okunurken bir hata oluştu.", ex);
            return;
        }

        CancelPendingAiRequest();
        var cts = new CancellationTokenSource();
        _aiRequestCts = cts;
        int requestVersion = ++_aiRequestVersion;
        int requestedProjectId = selectedProject.Id;

        _aiQuestionBubbleLabel.Text = question;
        _aiQuestionBubbleHost.Visible = true;
        _aiAnswerMemo.Text = string.Empty;
        SetAiBusyState(true, $"'{selectedProject.Name}' projesi için AI yanıtı hazırlanıyor...");

        try
        {
            string answer = await _aiService.AskAsync(
                selectedProject,
                projectKnowledge,
                question,
                cts.Token);

            if (IsDisposed || requestVersion != _aiRequestVersion || GetSelectedProjectId(_aiProjectLookUp) != requestedProjectId)
            {
                return;
            }

            _aiAnswerMemo.Text = answer.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            SetAiBusyState(false, $"Yanıt alındı — Model: {_aiService.SelectedModel}");
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            // Cancelled intentionally when switching projects or closing the window.
        }
        catch (ValidationException ex)
        {
            if (!IsDisposed && requestVersion == _aiRequestVersion)
            {
                SetAiBusyState(false, ex.Message);
                ShowWarning(ex.Message);
            }
        }
        catch (TimeoutException ex)
        {
            if (!IsDisposed && requestVersion == _aiRequestVersion)
            {
                SetAiBusyState(false, ex.Message);
                ShowError("AI isteği zaman aşımına uğradı.", ex);
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed && requestVersion == _aiRequestVersion)
            {
                SetAiBusyState(false, ex.Message);
                ShowError("AI yanıtı alınamadı.", ex);
            }
        }
        finally
        {
            if (ReferenceEquals(_aiRequestCts, cts))
            {
                _aiRequestCts = null;
            }

            cts.Dispose();
        }
    }

    private void BuildShellLayout()
    {
        // Top dark-navy application header matching reference UI
        var topBar = new PanelControl
        {
            Dock = DockStyle.Top,
            Height = 46,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(16, 0, 16, 0)
        };
        topBar.Appearance.BackColor = UiTheme.NavyHeader;
        topBar.Appearance.Options.UseBackColor = true;

        var brandFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            AutoSize = true,
            WrapContents = false,
            BackColor = UiTheme.NavyHeader,
            Padding = new Padding(0, 10, 0, 0)
        };
        var brandPic = new PictureBox
        {
            Image = UiTheme.CreateIcon("brand", Color.White, 22),
            Size = new Size(24, 24),
            SizeMode = PictureBoxSizeMode.CenterImage,
            Margin = new Padding(0, 1, 10, 0),
            BackColor = Color.Transparent
        };
        var brandTitle = new LabelControl
        {
            Text = "Project Brain Lite",
            AutoSizeMode = LabelAutoSizeMode.Default
        };
        brandTitle.Appearance.Font = new Font(UiTheme.FontFamilyName, 11.5F, FontStyle.Bold);
        brandTitle.Appearance.ForeColor = Color.White;
        brandFlow.Controls.Add(brandPic);
        brandFlow.Controls.Add(brandTitle);

        var topSubtitle = new LabelControl
        {
            Text = "Yazılım Projesi Bilgi ve Geliştirici Oryantasyon Sistemi",
            Dock = DockStyle.Right,
            AutoSizeMode = LabelAutoSizeMode.None,
            Width = 360
        };
        topSubtitle.Appearance.Font = new Font(UiTheme.FontFamilyName, 8.8F, FontStyle.Regular);
        topSubtitle.Appearance.ForeColor = Color.FromArgb(203, 213, 225);
        topSubtitle.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
        topSubtitle.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        topBar.Controls.Add(topSubtitle);
        topBar.Controls.Add(brandFlow);

        // Left navigation sidebar
        var sidebar = new PanelControl
        {
            Dock = DockStyle.Left,
            Width = 200,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(10, 14, 10, 14)
        };
        sidebar.Appearance.BackColor = UiTheme.SidebarBackground;
        sidebar.Appearance.Options.UseBackColor = true;

        var sidebarBorder = new Panel
        {
            Dock = DockStyle.Left,
            Width = 1,
            BackColor = UiTheme.GridLineColor
        };

        var navStack = new Panel
        {
            Dock = DockStyle.Top,
            Height = 160,
            BackColor = UiTheme.SidebarBackground
        };

        Panel aiRow = WrapNavButton(_navAiButton, _navAiAccent);
        Panel knowledgeRow = WrapNavButton(_navKnowledgeButton, _navKnowledgeAccent);
        Panel projectsRow = WrapNavButton(_navProjectsButton, _navProjectsAccent);

        _navProjectsButton.Click += (_, _) => _tabControl.SelectedTabPageIndex = 0;
        _navKnowledgeButton.Click += (_, _) => _tabControl.SelectedTabPageIndex = 1;
        _navAiButton.Click += (_, _) => _tabControl.SelectedTabPageIndex = 2;

        navStack.Controls.Add(aiRow);
        navStack.Controls.Add(knowledgeRow);
        navStack.Controls.Add(projectsRow);
        sidebar.Controls.Add(navStack);

        var contentHost = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyles.NoBorder
        };
        contentHost.Appearance.BackColor = UiTheme.SurfaceWhite;
        contentHost.Appearance.Options.UseBackColor = true;
        contentHost.Controls.Add(_tabControl);

        Controls.Add(contentHost);
        Controls.Add(sidebarBorder);
        Controls.Add(sidebar);
        Controls.Add(topBar);
    }

    private void SyncSidebarSelection()
    {
        int index = _tabControl.SelectedTabPageIndex;

        UiTheme.SetNavButtonActive(_navProjectsButton, index == 0);
        UiTheme.SetNavButtonActive(_navKnowledgeButton, index == 1);
        UiTheme.SetNavButtonActive(_navAiButton, index == 2);

        _navProjectsAccent.Visible = index == 0;
        _navKnowledgeAccent.Visible = index == 1;
        _navAiAccent.Visible = index == 2;

        _navProjectsButton.ImageOptions.Image = UiTheme.CreateIcon("folder", index == 0 ? UiTheme.NavActiveText : UiTheme.TextSecondary, 17);
        _navKnowledgeButton.ImageOptions.Image = UiTheme.CreateIcon("doc", index == 1 ? UiTheme.NavActiveText : UiTheme.TextSecondary, 17);
        _navAiButton.ImageOptions.Image = UiTheme.CreateIcon("bot", index == 2 ? UiTheme.NavActiveText : UiTheme.TextSecondary, 17);
    }

    private async void OnMainFormLoad(object? sender, EventArgs e)
    {
        RefreshProjects();
        await RefreshAvailableModelsAsync();
    }

    private void OnMainFormClosing(object? sender, FormClosingEventArgs e)
    {
        CancelPendingAiRequest();
    }

    private void BuildProjectsTab()
    {
        var panel = CreateTabContainer();
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = UiTheme.SurfaceWhite
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        PanelControl pageHeader = UiTheme.CreatePageHeader(
            "Projeler",
            "Projeleri yönetin ve temel bilgilerini görüntüleyin.",
            UiTheme.CreateIcon("folder", UiTheme.NavyHeader, 24));

        var toolbarRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.SurfaceWhite,
            Margin = new Padding(0, 0, 0, 8)
        };
        toolbarRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        toolbarRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var leftButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            BackColor = UiTheme.SurfaceWhite,
            Margin = new Padding(0)
        };
        leftButtons.Controls.Add(_addProjectButton);
        leftButtons.Controls.Add(_editProjectButton);
        leftButtons.Controls.Add(_deleteProjectButton);

        toolbarRow.Controls.Add(leftButtons, 0, 0);
        toolbarRow.Controls.Add(_exportPdfButton, 1, 0);

        UiTheme.StyleGridView(_projectsGridView);
        _projectsGridView.Columns.AddRange(new[]
        {
            CreateColumn(nameof(Project.Id), "Id", 52, 0, fixedWidth: true),
            CreateColumn(nameof(Project.Name), "Proje Adı", 220, 1),
            CreateColumn(nameof(Project.Technologies), "Teknolojiler", 280, 2),
            CreateDateColumn(nameof(Project.CreatedAt), "Oluşturulma Tarihi", 145, 3)
        });

        _projectsGridView.FocusedRowChanged += (_, _) => UpdateProjectsState();
        _projectsGridView.RowCountChanged += (_, _) => UpdateProjectsState();
        _projectsGridView.DoubleClick += OnProjectsGridDoubleClick;

        _addProjectButton.Click += OnAddProjectClick;
        _editProjectButton.Click += OnEditProjectClick;
        _deleteProjectButton.Click += OnDeleteProjectClick;
        _exportPdfButton.Click += OnExportPdfClick;

        // Bottom Proje Detayları card matching mockup
        PanelControl detailsCard = UiTheme.CreateCardPanel();
        detailsCard.Margin = new Padding(0, 12, 0, 4);

        var detailsLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            BackColor = UiTheme.CardBackground
        };
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));

        var detailsHeading = new LabelControl
        {
            Text = "Proje Detayları",
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 0, 0, 4)
        };
        detailsHeading.Appearance.Font = new Font(UiTheme.FontFamilyName, 10.5F, FontStyle.Bold);
        detailsHeading.Appearance.ForeColor = UiTheme.TextPrimary;

        detailsLayout.Controls.Add(detailsHeading, 0, 0);
        detailsLayout.SetColumnSpan(detailsHeading, 2);
        detailsLayout.Controls.Add(CreateDetailKeyLabel("Proje Adı:"), 0, 1);
        detailsLayout.Controls.Add(_detailNameValue, 1, 1);
        detailsLayout.Controls.Add(CreateDetailKeyLabel("Açıklama:"), 0, 2);
        detailsLayout.Controls.Add(_detailDescriptionValue, 1, 2);
        detailsLayout.Controls.Add(CreateDetailKeyLabel("Teknolojiler:"), 0, 3);
        detailsLayout.Controls.Add(_detailTechnologiesValue, 1, 3);
        detailsLayout.Controls.Add(CreateDetailKeyLabel("GitHub:"), 0, 4);
        detailsLayout.Controls.Add(_detailGitHubLink, 1, 4);
        detailsLayout.Controls.Add(CreateDetailKeyLabel("Proje Dosyası:"), 0, 5);
        detailsLayout.Controls.Add(_detailLocalPathValue, 1, 5);
        detailsCard.Controls.Add(detailsLayout);

        layout.Controls.Add(pageHeader, 0, 0);
        layout.Controls.Add(toolbarRow, 0, 1);
        layout.Controls.Add(_projectsGrid, 0, 2);
        layout.Controls.Add(detailsCard, 0, 3);
        layout.Controls.Add(_projectsStatusLabel, 0, 4);

        panel.Controls.Add(layout);
        _projectsTab.Controls.Add(panel);
    }

    private void BuildKnowledgeTab()
    {
        var panel = CreateTabContainer();
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = UiTheme.SurfaceWhite
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 162F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        PanelControl pageHeader = UiTheme.CreatePageHeader(
            "Proje Bilgileri",
            "Seçilen projeye ait bilgi ve dokümantasyon kayıtlarını yönetin.",
            UiTheme.CreateIcon("doc", UiTheme.NavyHeader, 24));

        var selectorBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            BackColor = UiTheme.SurfaceWhite,
            Margin = new Padding(0, 0, 0, 4)
        };
        var selectorLabel = new LabelControl
        {
            Text = "Proje:",
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 7, 10, 0)
        };
        selectorLabel.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F, FontStyle.Bold);
        selectorLabel.Appearance.ForeColor = UiTheme.TextPrimary;

        _knowledgeProjectLookUp.Width = 310;
        _knowledgeProjectLookUp.Height = 30;
        _knowledgeProjectLookUp.Margin = new Padding(0, 2, 0, 0);
        _knowledgeProjectLookUp.EditValueChanged += OnKnowledgeProjectChanged;

        selectorBar.Controls.Add(selectorLabel);
        selectorBar.Controls.Add(_knowledgeProjectLookUp);

        var actionButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            BackColor = UiTheme.SurfaceWhite,
            Margin = new Padding(0, 0, 0, 6)
        };
        actionButtons.Controls.Add(_addKnowledgeButton);
        actionButtons.Controls.Add(_editKnowledgeButton);
        actionButtons.Controls.Add(_deleteKnowledgeButton);
        actionButtons.Controls.Add(_importFolderDocsButton);

        UiTheme.StyleGridView(_knowledgeGridView);
        _knowledgeGridView.Columns.AddRange(new[]
        {
            CreateColumn(nameof(KnowledgeItem.Id), "Id", 52, 0, fixedWidth: true),
            CreateColumn(nameof(KnowledgeItem.Title), "Başlık", 260, 1),
            CreateColumn(nameof(KnowledgeItem.Category), "Kategori", 145, 2),
            CreateDateColumn(nameof(KnowledgeItem.CreatedAt), "Oluşturulma Tarihi", 145, 3)
        });

        _knowledgeGridView.FocusedRowChanged += (_, _) => UpdateKnowledgeState();
        _knowledgeGridView.RowCountChanged += (_, _) => UpdateKnowledgeState();
        _knowledgeGridView.DoubleClick += OnKnowledgeGridDoubleClick;

        _addKnowledgeButton.Click += OnAddKnowledgeClick;
        _editKnowledgeButton.Click += OnEditKnowledgeClick;
        _deleteKnowledgeButton.Click += OnDeleteKnowledgeClick;
        _importFolderDocsButton.Click += OnImportFolderDocsClick;

        // Bottom Knowledge Preview card matching mockup
        PanelControl previewCard = UiTheme.CreateCardPanel();
        previewCard.Margin = new Padding(0, 12, 0, 4);

        var previewLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = UiTheme.CardBackground
        };
        previewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        previewLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        previewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        previewLayout.Controls.Add(_knowledgePreviewTitle, 0, 0);
        previewLayout.Controls.Add(_knowledgePreviewContent, 0, 1);
        previewCard.Controls.Add(previewLayout);

        layout.Controls.Add(pageHeader, 0, 0);
        layout.Controls.Add(selectorBar, 0, 1);
        layout.Controls.Add(actionButtons, 0, 2);
        layout.Controls.Add(_knowledgeGrid, 0, 3);
        layout.Controls.Add(previewCard, 0, 4);
        layout.Controls.Add(_knowledgeStatusLabel, 0, 5);

        panel.Controls.Add(layout);
        _knowledgeTab.Controls.Add(panel);
    }

    private void BuildAiTab()
    {
        var panel = CreateTabContainer();
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = UiTheme.SurfaceWhite
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        PanelControl pageHeader = UiTheme.CreatePageHeader(
            "AI Asistan",
            "Proje hakkında sorular sorun ve yapay zekâdan yanıt alın.",
            UiTheme.CreateIcon("bot", UiTheme.NavyHeader, 24));

        var selectorBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            BackColor = UiTheme.SurfaceWhite,
            Margin = new Padding(0, 0, 0, 8)
        };
        selectorBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        selectorBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        selectorBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        selectorBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        selectorBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));

        var projectLabel = new LabelControl
        {
            Text = "Proje:",
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 7, 8, 0)
        };
        projectLabel.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F, FontStyle.Bold);
        projectLabel.Appearance.ForeColor = UiTheme.TextPrimary;

        _aiProjectLookUp.Dock = DockStyle.Fill;
        _aiProjectLookUp.Margin = new Padding(0, 2, 16, 0);
        _aiProjectLookUp.EditValueChanged += OnAiProjectChanged;

        var modelLabel = new LabelControl
        {
            Text = "Model:",
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 7, 8, 0)
        };
        modelLabel.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F, FontStyle.Bold);
        modelLabel.Appearance.ForeColor = UiTheme.TextPrimary;

        _aiModelComboBox.Dock = DockStyle.Fill;
        _aiModelComboBox.Margin = new Padding(0, 2, 10, 0);
        _aiModelComboBox.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        _aiModelComboBox.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _aiModelComboBox.Properties.NullText = "Model algılanmadı";
        _aiModelComboBox.EditValueChanged += OnAiModelChanged;

        _refreshModelsButton.Height = 32;
        _refreshModelsButton.Margin = new Padding(2, 1, 0, 0);
        _refreshModelsButton.Click += async (_, _) => await RefreshAvailableModelsAsync();

        selectorBar.Controls.Add(projectLabel, 0, 0);
        selectorBar.Controls.Add(_aiProjectLookUp, 1, 0);
        selectorBar.Controls.Add(modelLabel, 2, 0);
        selectorBar.Controls.Add(_aiModelComboBox, 3, 0);
        selectorBar.Controls.Add(_refreshModelsButton, 4, 0);

        // Conversational Q&A container card matching mockup (single current Q&A, no history)
        PanelControl conversationCard = UiTheme.CreateCardPanel(UiTheme.SurfaceWhite);
        conversationCard.Padding = new Padding(16, 14, 16, 14);
        conversationCard.Margin = new Padding(0, 0, 0, 10);

        // Top-right user question bubble
        var userBubbleRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = UiTheme.SurfaceWhite
        };
        userBubbleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
        userBubbleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
        userBubbleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));

        PanelControl userBubble = UiTheme.CreateCardPanel(UiTheme.ChatBubbleUser);
        userBubble.BorderStyle = BorderStyles.NoBorder;
        userBubble.Padding = new Padding(10, 4, 10, 4);
        userBubble.Controls.Add(_aiQuestionBubbleLabel);

        var userAvatar = new PictureBox
        {
            Image = UiTheme.CreateIcon("user-badge", UiTheme.NavyHeader, 30),
            Size = new Size(32, 32),
            SizeMode = PictureBoxSizeMode.CenterImage,
            Margin = new Padding(8, 4, 0, 0),
            BackColor = Color.Transparent
        };

        userBubbleRow.Controls.Add(userBubble, 1, 0);
        userBubbleRow.Controls.Add(userAvatar, 2, 0);
        _aiQuestionBubbleHost.Controls.Add(userBubbleRow);

        // AI response bubble with bot avatar on left
        var aiResponseRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.SurfaceWhite
        };
        aiResponseRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46F));
        aiResponseRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var botAvatar = new PictureBox
        {
            Image = UiTheme.CreateIcon("bot-badge", UiTheme.PrimaryBlue, 34),
            Size = new Size(36, 36),
            SizeMode = PictureBoxSizeMode.CenterImage,
            Margin = new Padding(0, 2, 10, 0),
            BackColor = Color.Transparent
        };

        PanelControl aiBubble = UiTheme.CreateCardPanel(UiTheme.ChatBubbleAi);
        aiBubble.BorderStyle = BorderStyles.NoBorder;
        aiBubble.Padding = new Padding(14, 12, 14, 12);

        _aiAnswerMemo.Properties.ReadOnly = true;
        _aiAnswerMemo.Properties.BorderStyle = BorderStyles.NoBorder;
        _aiAnswerMemo.Properties.Appearance.BackColor = UiTheme.ChatBubbleAi;
        _aiAnswerMemo.Properties.Appearance.ForeColor = UiTheme.TextPrimary;
        _aiAnswerMemo.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.8F);
        _aiAnswerMemo.Properties.Appearance.Options.UseBackColor = true;
        _aiAnswerMemo.Properties.Appearance.Options.UseForeColor = true;
        _aiAnswerMemo.Properties.Appearance.Options.UseFont = true;
        _aiAnswerMemo.Properties.NullValuePrompt = "Seçili proje hakkında soru sorduğunuzda yanıt burada görüntülenecektir.";
        _aiAnswerMemo.Properties.NullValuePromptShowForEmptyValue = true;

        aiBubble.Controls.Add(_aiAnswerMemo);
        aiBubble.Controls.Add(_aiLoadingIndicator);

        aiResponseRow.Controls.Add(botAvatar, 0, 0);
        aiResponseRow.Controls.Add(aiBubble, 1, 0);

        conversationCard.Controls.Add(aiResponseRow);
        conversationCard.Controls.Add(_aiQuestionBubbleHost);

        // Bottom prompt input bar matching mockup
        var inputBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UiTheme.SurfaceWhite,
            Margin = new Padding(0, 0, 0, 4)
        };
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        inputBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        _aiQuestionMemo.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.8F);
        _aiQuestionMemo.Properties.NullValuePrompt = "Proje hakkında bir soru yazın...";
        _aiQuestionMemo.Properties.NullValuePromptShowForEmptyValue = true;
        _aiQuestionMemo.Properties.ScrollBars = ScrollBars.None;
        _aiQuestionMemo.KeyDown += OnAiQuestionKeyDown;

        _askAiButton.Click += async (_, _) => await AskCurrentQuestionAsync();

        inputBar.Controls.Add(_aiQuestionMemo, 0, 0);
        inputBar.Controls.Add(_askAiButton, 1, 0);

        layout.Controls.Add(pageHeader, 0, 0);
        layout.Controls.Add(selectorBar, 0, 1);
        layout.Controls.Add(conversationCard, 0, 2);
        layout.Controls.Add(inputBar, 0, 3);
        layout.Controls.Add(_aiStatusLabel, 0, 4);

        panel.Controls.Add(layout);
        _aiTab.Controls.Add(panel);
    }

    private async void OnAiQuestionKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift && _askAiButton.Enabled)
        {
            e.SuppressKeyPress = true;
            await AskCurrentQuestionAsync();
        }
    }

    private void OnGitHubLinkClick(object? sender, HyperlinkClickEventArgs e)
    {
        string url = e.Link?.Trim() ?? string.Empty;
        if (!Project.IsValidHttpUrl(url))
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            ShowError("GitHub adresi tarayıcıda açılamadı.", ex);
        }
    }

    private void OnAddProjectClick(object? sender, EventArgs e)
    {
        using var dialog = new ProjectForm();
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            Project saved = _projectRepository.Add(dialog.ProjectData);
            int syncedCount = SyncKnowledgeFromLocalPath(saved);
            RefreshProjects(saved.Id);

            if (syncedCount > 0)
            {
                XtraMessageBox.Show(
                    this,
                    $"Proje kaydedildi ve yerel klasörden {syncedCount} doküman 'Proje Bilgileri' sekmesine aktarıldı.",
                    "Klasör Dokümanları Aktarıldı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (ValidationException ex)
        {
            ShowWarning(ex.Message);
        }
        catch (Exception ex)
        {
            ShowError("Proje eklenirken bir hata oluştu.", ex);
        }
    }

    private void OnEditProjectClick(object? sender, EventArgs e)
    {
        Project? selected = GetSelectedProject();
        if (selected is null)
        {
            return;
        }

        using var dialog = new ProjectForm(selected);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _projectRepository.Update(dialog.ProjectData);
            int syncedCount = SyncKnowledgeFromLocalPath(dialog.ProjectData);
            RefreshProjects(selected.Id);

            if (syncedCount > 0)
            {
                XtraMessageBox.Show(
                    this,
                    $"Proje güncellendi ve yerel klasörden {syncedCount} doküman 'Proje Bilgileri' sekmesine aktarıldı.",
                    "Klasör Dokümanları Aktarıldı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        catch (ValidationException ex)
        {
            ShowWarning(ex.Message);
        }
        catch (Exception ex)
        {
            ShowError("Proje güncellenirken bir hata oluştu.", ex);
        }
    }

    private void OnDeleteProjectClick(object? sender, EventArgs e)
    {
        Project? selected = GetSelectedProject();
        if (selected is null)
        {
            return;
        }

        DialogResult confirmation = XtraMessageBox.Show(
            this,
            $"'{selected.Name}' projesini ve bu projeye bağlı tüm bilgi kayıtlarını silmek istediğinize emin misiniz?",
            "Proje Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _projectRepository.Delete(selected.Id);
            RefreshProjects();
        }
        catch (Exception ex)
        {
            ShowError("Proje silinirken bir hata oluştu.", ex);
        }
    }

    private void OnExportPdfClick(object? sender, EventArgs e)
    {
        Project? selected = GetSelectedProject();
        if (selected is null)
        {
            ShowWarning("PDF olarak kaydetmek için önce bir proje seçmelisiniz.");
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            Title = "Proje Raporunu PDF Olarak Kaydet",
            Filter = "PDF Dosyaları (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = BuildSafePdfFileName(selected.Name)
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            List<KnowledgeItem> items = _knowledgeRepository.Find(k => k.ProjectId == selected.Id);
            _pdfService.ExportProjectToPdf(selected, items, saveDialog.FileName);

            XtraMessageBox.Show(
                this,
                $"Proje raporu PDF olarak başarıyla kaydedildi:\n{saveDialog.FileName}",
                "PDF Dışa Aktarma",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("PDF raporu kaydedilirken bir hata oluştu.", ex);
        }
    }

    private void OnKnowledgeProjectChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingProjectSelectors)
        {
            return;
        }

        RefreshKnowledgeForSelectedProject();
    }

    private void OnAiProjectChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingProjectSelectors)
        {
            return;
        }

        CancelPendingAiRequest();
        ClearAiConversationDisplay();
        UpdateAiState();
    }

    private void OnAiModelChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingModels)
        {
            return;
        }

        string selectedModel = _aiModelComboBox.EditValue?.ToString() ?? string.Empty;
        _aiService.SelectedModel = selectedModel;
        UpdateAiState();
    }

    private void OnAddKnowledgeClick(object? sender, EventArgs e)
    {
        Project? selectedProject = GetSelectedProjectFromSelector(_knowledgeProjectLookUp);
        if (selectedProject is null)
        {
            ShowWarning("Bilgi eklemek için önce bir proje seçmelisiniz.");
            return;
        }

        using var dialog = new KnowledgeForm(selectedProject.Id, selectedProject.Name);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            KnowledgeItem saved = _knowledgeRepository.Add(dialog.KnowledgeData);
            RefreshKnowledgeForSelectedProject(saved.Id);
        }
        catch (ValidationException ex)
        {
            ShowWarning(ex.Message);
        }
        catch (Exception ex)
        {
            ShowError("Bilgi kaydı eklenirken bir hata oluştu.", ex);
        }
    }

    private void OnEditKnowledgeClick(object? sender, EventArgs e)
    {
        Project? selectedProject = GetSelectedProjectFromSelector(_knowledgeProjectLookUp);
        KnowledgeItem? selectedItem = GetSelectedKnowledgeItem();
        if (selectedProject is null || selectedItem is null)
        {
            return;
        }

        using var dialog = new KnowledgeForm(selectedProject.Id, selectedProject.Name, selectedItem);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _knowledgeRepository.Update(dialog.KnowledgeData);
            RefreshKnowledgeForSelectedProject(selectedItem.Id);
        }
        catch (ValidationException ex)
        {
            ShowWarning(ex.Message);
        }
        catch (Exception ex)
        {
            ShowError("Bilgi kaydı güncellenirken bir hata oluştu.", ex);
        }
    }

    private void OnImportFolderDocsClick(object? sender, EventArgs e)
    {
        Project? selectedProject = GetSelectedProjectFromSelector(_knowledgeProjectLookUp);
        if (selectedProject is null)
        {
            ShowWarning("Doküman taramak için önce bir proje seçmelisiniz.");
            return;
        }

        if (string.IsNullOrWhiteSpace(selectedProject.LocalPath))
        {
            ShowWarning("Bu proje için yerel bir klasör veya dosya seçilmemiş. 'Projeler' sekmesinden 'Düzenle' ile proje klasörünü seçebilirsiniz.");
            return;
        }

        try
        {
            int syncedCount = SyncKnowledgeFromLocalPath(selectedProject);
            RefreshProjects(selectedProject.Id);

            XtraMessageBox.Show(
                this,
                syncedCount > 0
                    ? $"'{selectedProject.Name}' klasöründen {syncedCount} doküman kaydı 'Proje Bilgileri' listesine aktarıldı/güncellendi."
                    : "Klasördeki tüm dokümanlar zaten güncel veya aktarılacak yeni doküman bulunamadı.",
                "Klasörden Doküman Tarama",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Klasörden dokümanlar aktarılırken bir hata oluştu.", ex);
        }
    }

    /// <summary>
    /// Scans the project's local folder/file and imports documentation entries into <see cref="KnowledgeItem"/> records without duplicates.
    /// </summary>
    /// <param name="project">The project whose <see cref="Project.LocalPath"/> should be scanned.</param>
    /// <returns>The number of added or updated knowledge records.</returns>
    public int SyncKnowledgeFromLocalPath(Project project)
    {
        if (project is null || project.Id <= 0 || string.IsNullOrWhiteSpace(project.LocalPath))
        {
            return 0;
        }

        // Populate blank Description / Technologies automatically from folder metadata if available.
        if (string.IsNullOrWhiteSpace(project.Description) || string.IsNullOrWhiteSpace(project.Technologies))
        {
            (string detectedDesc, string detectedTech) = ProjectFileReader.InspectProjectMetadata(project.LocalPath);
            bool metadataChanged = false;

            if (string.IsNullOrWhiteSpace(project.Description) && !string.IsNullOrWhiteSpace(detectedDesc))
            {
                project.Description = detectedDesc;
                metadataChanged = true;
            }

            if (string.IsNullOrWhiteSpace(project.Technologies) && !string.IsNullOrWhiteSpace(detectedTech))
            {
                project.Technologies = detectedTech;
                metadataChanged = true;
            }

            if (metadataChanged)
            {
                _projectRepository.Update(project);
            }
        }

        List<KnowledgeItem> extracted = ProjectFileReader.ExtractKnowledgeItems(project.Id, project.LocalPath);
        if (extracted.Count == 0)
        {
            return 0;
        }

        List<KnowledgeItem> existingItems = _knowledgeRepository.Find(k => k.ProjectId == project.Id);
        int changes = 0;

        foreach (KnowledgeItem candidate in extracted)
        {
            KnowledgeItem? existing = existingItems.FirstOrDefault(
                item => item.Title.Equals(candidate.Title, StringComparison.OrdinalIgnoreCase));

            if (existing is null)
            {
                _knowledgeRepository.Add(candidate);
                existingItems.Add(candidate);
                changes++;
            }
            else if (!string.Equals(existing.Content, candidate.Content, StringComparison.Ordinal)
                || !string.Equals(existing.Category, candidate.Category, StringComparison.Ordinal))
            {
                existing.Category = candidate.Category;
                existing.Content = candidate.Content;
                _knowledgeRepository.Update(existing);
                changes++;
            }
        }

        return changes;
    }

    private void OnDeleteKnowledgeClick(object? sender, EventArgs e)
    {
        KnowledgeItem? selectedItem = GetSelectedKnowledgeItem();
        if (selectedItem is null)
        {
            return;
        }

        DialogResult confirmation = XtraMessageBox.Show(
            this,
            $"'{selectedItem.Title}' bilgi kaydını silmek istediğinize emin misiniz?",
            "Bilgi Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _knowledgeRepository.Delete(selectedItem.Id);
            RefreshKnowledgeForSelectedProject();
        }
        catch (Exception ex)
        {
            ShowError("Bilgi kaydı silinirken bir hata oluştu.", ex);
        }
    }

    private void PopulateModelSelector(List<string> models)
    {
        _isUpdatingModels = true;
        try
        {
            _aiModelComboBox.Properties.Items.Clear();
            foreach (string model in models)
            {
                _aiModelComboBox.Properties.Items.Add(model);
            }

            if (models.Count == 0)
            {
                _aiModelComboBox.EditValue = null;
                return;
            }

            if (!string.IsNullOrWhiteSpace(_aiService.SelectedModel) &&
                models.Contains(_aiService.SelectedModel, StringComparer.OrdinalIgnoreCase))
            {
                string exact = models.First(m => m.Equals(_aiService.SelectedModel, StringComparison.OrdinalIgnoreCase));
                _aiModelComboBox.EditValue = exact;
                _aiService.SelectedModel = exact;
            }
            else
            {
                _aiModelComboBox.EditValue = models[0];
                _aiService.SelectedModel = models[0];
            }
        }
        finally
        {
            _isUpdatingModels = false;
        }
    }

    private void ClearAiConversationDisplay()
    {
        _aiQuestionBubbleLabel.Text = string.Empty;
        _aiQuestionBubbleHost.Visible = false;
        _aiAnswerMemo.Text = string.Empty;
    }

    private void CancelPendingAiRequest()
    {
        _aiRequestVersion++;

        CancellationTokenSource? existing = _aiRequestCts;
        _aiRequestCts = null;
        if (existing is not null)
        {
            try
            {
                existing.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // Already disposed by completing task.
            }
        }

        if (_isAiBusy && !IsDisposed)
        {
            SetAiBusyState(false);
        }
    }

    private void SetAiBusyState(bool busy, string? statusMessage = null)
    {
        _isAiBusy = busy;
        _aiLoadingIndicator.Visible = busy;
        _aiLoadingIndicator.Properties.Stopped = !busy;
        _aiQuestionMemo.Properties.ReadOnly = busy;
        _aiModelComboBox.Enabled = !busy;
        _refreshModelsButton.Enabled = !busy;

        if (!string.IsNullOrWhiteSpace(statusMessage))
        {
            _aiStatusLabel.Text = statusMessage;
        }

        UpdateAiState();
    }

    private Project? GetSelectedProject()
    {
        return _projectsGridView.GetFocusedRow() as Project;
    }

    private KnowledgeItem? GetSelectedKnowledgeItem()
    {
        return _knowledgeGridView.GetFocusedRow() as KnowledgeItem;
    }

    private int? GetSelectedProjectId(LookUpEdit lookUp)
    {
        return lookUp.EditValue is int id && id > 0 ? id : null;
    }

    private Project? GetSelectedProjectFromSelector(LookUpEdit lookUp)
    {
        int? projectId = GetSelectedProjectId(lookUp);
        return projectId is int id ? _projects.FirstOrDefault(p => p.Id == id) : null;
    }

    private void BindProjectSelector(LookUpEdit lookUp, int? preferredProjectId)
    {
        lookUp.Properties.DataSource = null;
        lookUp.Properties.DataSource = _projects;

        if (preferredProjectId is int id && _projects.Any(p => p.Id == id))
        {
            lookUp.EditValue = id;
        }
        else if (_projects.Count > 0)
        {
            lookUp.EditValue = _projects[0].Id;
        }
        else
        {
            lookUp.EditValue = null;
        }
    }

    private void SelectProjectRowInGrid(int? projectId)
    {
        if (projectId is not int id)
        {
            return;
        }

        int index = _projects.FindIndex(p => p.Id == id);
        if (index >= 0)
        {
            int rowHandle = _projectsGridView.GetRowHandle(index);
            if (rowHandle >= 0)
            {
                _projectsGridView.FocusedRowHandle = rowHandle;
            }
        }
    }

    private void SelectKnowledgeRowInGrid(int? knowledgeId)
    {
        if (knowledgeId is not int id)
        {
            return;
        }

        int index = _knowledgeItems.FindIndex(k => k.Id == id);
        if (index >= 0)
        {
            int rowHandle = _knowledgeGridView.GetRowHandle(index);
            if (rowHandle >= 0)
            {
                _knowledgeGridView.FocusedRowHandle = rowHandle;
            }
        }
    }

    private void UpdateProjectsState()
    {
        Project? selected = GetSelectedProject();
        bool hasSelection = selected is not null;
        _editProjectButton.Enabled = hasSelection;
        _deleteProjectButton.Enabled = hasSelection;
        _exportPdfButton.Enabled = hasSelection;

        if (selected is null)
        {
            _detailNameValue.Text = "—";
            _detailDescriptionValue.Text = "Detayları görüntülemek için listeden bir proje seçin.";
            _detailTechnologiesValue.Text = "—";
            _detailGitHubLink.Text = "—";
            _detailGitHubLink.Appearance.ForeColor = UiTheme.TextMuted;
            _detailGitHubLink.Cursor = Cursors.Default;
            _detailLocalPathValue.Text = "—";
        }
        else
        {
            _detailNameValue.Text = selected.Name;
            _detailDescriptionValue.Text = string.IsNullOrWhiteSpace(selected.Description) ? "Belirtilmemiş" : selected.Description;
            _detailTechnologiesValue.Text = string.IsNullOrWhiteSpace(selected.Technologies) ? "Belirtilmemiş" : selected.Technologies;
            _detailLocalPathValue.Text = string.IsNullOrWhiteSpace(selected.LocalPath) ? "Belirtilmemiş" : selected.LocalPath;

            if (string.IsNullOrWhiteSpace(selected.GitHubUrl))
            {
                _detailGitHubLink.Text = "Belirtilmemiş";
                _detailGitHubLink.Appearance.ForeColor = UiTheme.TextMuted;
                _detailGitHubLink.Cursor = Cursors.Default;
            }
            else
            {
                _detailGitHubLink.Text = $"<href={selected.GitHubUrl}>{selected.GitHubUrl}</href>";
                _detailGitHubLink.Appearance.ForeColor = UiTheme.PrimaryBlue;
                _detailGitHubLink.Cursor = Cursors.Hand;
            }
        }

        _projectsStatusLabel.Text = _projects.Count == 0
            ? "Henüz kayıtlı proje yok. 'Yeni Proje' düğmesi ile ilk projeyi ekleyebilirsiniz."
            : $"Toplam {_projects.Count} proje kayıtlı.";
    }

    private void UpdateKnowledgeState()
    {
        Project? selectedProject = GetSelectedProjectFromSelector(_knowledgeProjectLookUp);
        KnowledgeItem? selectedItem = GetSelectedKnowledgeItem();
        bool hasProject = selectedProject is not null;
        bool hasKnowledgeSelection = hasProject && selectedItem is not null;

        _addKnowledgeButton.Enabled = hasProject;
        _editKnowledgeButton.Enabled = hasKnowledgeSelection;
        _deleteKnowledgeButton.Enabled = hasKnowledgeSelection;
        _importFolderDocsButton.Enabled = hasProject && !string.IsNullOrWhiteSpace(selectedProject?.LocalPath);

        if (selectedItem is null)
        {
            _knowledgePreviewTitle.Text = "Bilgi Önizlemesi";
            _knowledgePreviewContent.Text = hasProject
                ? "İçeriği görüntülemek için listeden bir bilgi kaydı seçin veya 'Bilgi Ekle' ile yeni kayıt oluşturun."
                : "Önce bir proje seçin.";
        }
        else
        {
            _knowledgePreviewTitle.Text = $"{selectedItem.Title}  ({selectedItem.Category})";
            _knowledgePreviewContent.Text = selectedItem.Content.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        }

        if (!hasProject)
        {
            _knowledgeStatusLabel.Text = _projects.Count == 0
                ? "Bilgi eklemek için önce 'Projeler' sekmesinden bir proje oluşturun."
                : "Bilgileri görüntülemek için yukarıdan bir proje seçin.";
        }
        else if (_knowledgeItems.Count == 0)
        {
            _knowledgeStatusLabel.Text = $"'{selectedProject!.Name}' projesi için henüz bilgi kaydı yok.";
        }
        else
        {
            _knowledgeStatusLabel.Text = $"'{selectedProject!.Name}' projesinde {_knowledgeItems.Count} bilgi kaydı bulunuyor.";
        }
    }

    private void UpdateAiState()
    {
        Project? selectedProject = GetSelectedProjectFromSelector(_aiProjectLookUp);
        bool hasProject = selectedProject is not null;
        _askAiButton.Enabled = hasProject && !_isAiBusy;

        if (!_isAiBusy && string.IsNullOrWhiteSpace(_aiStatusLabel.Text))
        {
            _aiStatusLabel.Text = hasProject
                ? $"Seçili proje: '{selectedProject!.Name}'."
                : "Soru sormak için önce bir proje seçin.";
        }
    }

    private void ShowWarning(string message)
    {
        XtraMessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void ShowError(string message, Exception ex)
    {
        XtraMessageBox.Show(
            this,
            $"{message}\n\nDetay: {ex.Message}",
            "Hata",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private static string BuildSafePdfFileName(string projectName)
    {
        char[] invalidChars = Path.GetInvalidFileNameChars();
        string cleaned = new string(projectName
            .Trim()
            .Select(ch => invalidChars.Contains(ch) ? '_' : ch)
            .ToArray());

        return string.IsNullOrWhiteSpace(cleaned)
            ? "ProjeRaporu.pdf"
            : $"{cleaned}_Raporu.pdf";
    }

    private static Panel CreateNavAccentBar()
    {
        return new Panel
        {
            Dock = DockStyle.Left,
            Width = 4,
            BackColor = UiTheme.PrimaryBlue,
            Visible = false
        };
    }

    private static Panel WrapNavButton(SimpleButton button, Panel accentBar)
    {
        var row = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(0, 2, 0, 2),
            BackColor = UiTheme.SidebarBackground
        };
        button.Dock = DockStyle.Fill;
        row.Controls.Add(button);
        row.Controls.Add(accentBar);
        return row;
    }

    private static PanelControl CreateTabContainer()
    {
        var panel = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(22, 16, 22, 12)
        };
        panel.Appearance.BackColor = UiTheme.SurfaceWhite;
        panel.Appearance.Options.UseBackColor = true;
        return panel;
    }

    private static LabelControl CreateStatusLabel(string name)
    {
        var label = new LabelControl
        {
            Name = name,
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 4, 0, 0)
        };
        label.Appearance.Font = new Font(UiTheme.FontFamilyName, 8.8F);
        label.Appearance.ForeColor = UiTheme.TextMuted;
        return label;
    }

    private static LabelControl CreateDetailKeyLabel(string text)
    {
        var label = new LabelControl
        {
            Text = text,
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 2, 6, 2)
        };
        label.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.2F, FontStyle.Bold);
        label.Appearance.ForeColor = UiTheme.TextSecondary;
        return label;
    }

    private static LabelControl CreateDetailValueLabel(string name)
    {
        var label = new LabelControl
        {
            Name = name,
            Text = "—",
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 2, 0, 2)
        };
        label.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.2F, FontStyle.Regular);
        label.Appearance.ForeColor = UiTheme.TextPrimary;
        label.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        return label;
    }

    private static LookUpEdit CreateProjectLookUp(string name)
    {
        var lookUp = new LookUpEdit { Name = name };
        lookUp.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        lookUp.Properties.DisplayMember = nameof(Project.Name);
        lookUp.Properties.ValueMember = nameof(Project.Id);
        lookUp.Properties.NullText = "Bir proje seçin...";
        lookUp.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        lookUp.Properties.ShowFooter = false;
        lookUp.Properties.BestFitMode = BestFitMode.BestFitResizePopup;
        lookUp.Properties.Columns.Add(new LookUpColumnInfo(nameof(Project.Name), "Proje Adı"));
        lookUp.Properties.Columns.Add(new LookUpColumnInfo(nameof(Project.Technologies), "Teknolojiler"));
        return lookUp;
    }

    private void OnProjectsGridDoubleClick(object? sender, EventArgs e)
    {
        Point point = _projectsGrid.PointToClient(Control.MousePosition);
        if (_projectsGridView.CalcHitInfo(point).InRow)
        {
            OnEditProjectClick(sender, e);
        }
    }

    private void OnKnowledgeGridDoubleClick(object? sender, EventArgs e)
    {
        Point point = _knowledgeGrid.PointToClient(Control.MousePosition);
        if (_knowledgeGridView.CalcHitInfo(point).InRow)
        {
            OnEditKnowledgeClick(sender, e);
        }
    }

    private static GridColumn CreateColumn(string fieldName, string caption, int width, int visibleIndex, bool fixedWidth = false)
    {
        var column = new GridColumn
        {
            FieldName = fieldName,
            Caption = caption,
            Visible = true,
            VisibleIndex = visibleIndex,
            Width = width
        };

        if (fixedWidth)
        {
            column.MinWidth = width;
            column.MaxWidth = width + 16;
            column.OptionsColumn.FixedWidth = true;
        }

        return column;
    }

    private static GridColumn CreateDateColumn(string fieldName, string caption, int width, int visibleIndex)
    {
        var column = CreateColumn(fieldName, caption, width, visibleIndex);
        column.DisplayFormat.FormatType = FormatType.DateTime;
        column.DisplayFormat.Format = CultureInfo.InvariantCulture;
        column.DisplayFormat.FormatString = "dd.MM.yyyy";
        return column;
    }
}
