using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using ProjectBrainLite.Data;
using ProjectBrainLite.Models;

namespace ProjectBrainLite.Forms;

/// <summary>
/// Main DevExpress desktop window for Project Brain Lite with Projeler, Proje Bilgileri, and AI Asistan tabs.
/// </summary>
public class MainForm : XtraForm
{
    private readonly IRepository<Project> _projectRepository;
    private readonly IRepository<KnowledgeItem> _knowledgeRepository;

    private List<Project> _projects = new();
    private List<KnowledgeItem> _knowledgeItems = new();
    private bool _isUpdatingProjectSelectors;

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
    private readonly LabelControl _projectsStatusLabel;

    // Proje Bilgileri tab controls
    private readonly LookUpEdit _knowledgeProjectLookUp;
    private readonly GridControl _knowledgeGrid;
    private readonly GridView _knowledgeGridView;
    private readonly SimpleButton _addKnowledgeButton;
    private readonly SimpleButton _editKnowledgeButton;
    private readonly SimpleButton _deleteKnowledgeButton;
    private readonly LabelControl _knowledgeStatusLabel;

    // AI Asistan tab controls
    private readonly LookUpEdit _aiProjectLookUp;
    private readonly MemoEdit _aiQuestionMemo;
    private readonly SimpleButton _askAiButton;
    private readonly MemoEdit _aiAnswerMemo;
    private readonly LabelControl _aiStatusLabel;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainForm"/> class.
    /// </summary>
    /// <param name="projectRepository">Optional project repository override; defaults to SQLite repository.</param>
    /// <param name="knowledgeRepository">Optional knowledge repository override; defaults to SQLite repository.</param>
    public MainForm(
        IRepository<Project>? projectRepository = null,
        IRepository<KnowledgeItem>? knowledgeRepository = null)
    {
        _projectRepository = projectRepository ?? new Repository<Project>();
        _knowledgeRepository = knowledgeRepository ?? new Repository<KnowledgeItem>();

        Text = "Project Brain Lite — Proje Bilgi ve Geliştirici Oryantasyon Sistemi";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(980, 620);
        MinimumSize = new Size(820, 520);

        _tabControl = new XtraTabControl
        {
            Name = "tabMain",
            Dock = DockStyle.Fill
        };

        _projectsTab = new XtraTabPage { Name = "tabProjects", Text = "Projeler" };
        _knowledgeTab = new XtraTabPage { Name = "tabKnowledge", Text = "Proje Bilgileri" };
        _aiTab = new XtraTabPage { Name = "tabAiAssistant", Text = "AI Asistan" };

        // Initialize Projeler controls
        _projectsGrid = new GridControl { Name = "gridProjects", Dock = DockStyle.Fill };
        _projectsGridView = new GridView(_projectsGrid) { Name = "viewProjects" };
        _projectsGrid.MainView = _projectsGridView;
        _addProjectButton = CreateActionButton("btnNewProject", "Yeni Proje", 115);
        _editProjectButton = CreateActionButton("btnEditProject", "Düzenle", 100);
        _deleteProjectButton = CreateActionButton("btnDeleteProject", "Sil", 90);
        _projectsStatusLabel = CreateStatusLabel("lblProjectsStatus");

        // Initialize Proje Bilgileri controls
        _knowledgeProjectLookUp = CreateProjectLookUp("lkpKnowledgeProject");
        _knowledgeGrid = new GridControl { Name = "gridKnowledge", Dock = DockStyle.Fill };
        _knowledgeGridView = new GridView(_knowledgeGrid) { Name = "viewKnowledge" };
        _knowledgeGrid.MainView = _knowledgeGridView;
        _addKnowledgeButton = CreateActionButton("btnAddKnowledge", "Bilgi Ekle", 115);
        _editKnowledgeButton = CreateActionButton("btnEditKnowledge", "Düzenle", 100);
        _deleteKnowledgeButton = CreateActionButton("btnDeleteKnowledge", "Sil", 90);
        _knowledgeStatusLabel = CreateStatusLabel("lblKnowledgeStatus");

        // Initialize AI Asistan controls
        _aiProjectLookUp = CreateProjectLookUp("lkpAiProject");
        _aiQuestionMemo = new MemoEdit { Name = "memoAiQuestion", Dock = DockStyle.Fill };
        _askAiButton = CreateActionButton("btnAskAi", "Soru Sor", 115);
        _aiAnswerMemo = new MemoEdit { Name = "memoAiAnswer", Dock = DockStyle.Fill };
        _aiStatusLabel = CreateStatusLabel("lblAiStatus");

        BuildProjectsTab();
        BuildKnowledgeTab();
        BuildAiTab();

        _tabControl.TabPages.AddRange(new[] { _projectsTab, _knowledgeTab, _aiTab });
        Controls.Add(_tabControl);

        Load += OnMainFormLoad;
    }

    /// <summary>
    /// Reloads all projects from the database and refreshes grids and project selectors across all tabs.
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
            _aiAnswerMemo.Text = string.Empty;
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

    private void OnMainFormLoad(object? sender, EventArgs e)
    {
        RefreshProjects();
    }

    private void BuildProjectsTab()
    {
        var panel = CreateTabContainer();
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, 10)
        };
        toolbar.Controls.Add(_addProjectButton);
        toolbar.Controls.Add(_editProjectButton);
        toolbar.Controls.Add(_deleteProjectButton);

        ConfigureReadOnlyGrid(_projectsGridView);
        _projectsGridView.Columns.AddRange(new[]
        {
            CreateColumn(nameof(Project.Name), "Proje Adı", 180, 0),
            CreateColumn(nameof(Project.Description), "Açıklama", 250, 1),
            CreateColumn(nameof(Project.Technologies), "Teknolojiler", 170, 2),
            CreateColumn(nameof(Project.GitHubUrl), "GitHub URL", 180, 3),
            CreateDateColumn(nameof(Project.CreatedAt), "Oluşturulma (UTC)", 130, 4)
        });

        _projectsGridView.FocusedRowChanged += (_, _) => UpdateProjectsState();
        _projectsGridView.RowCountChanged += (_, _) => UpdateProjectsState();
        _projectsGridView.DoubleClick += OnProjectsGridDoubleClick;

        _addProjectButton.Click += OnAddProjectClick;
        _editProjectButton.Click += OnEditProjectClick;
        _deleteProjectButton.Click += OnDeleteProjectClick;

        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(_projectsGrid, 0, 1);
        layout.Controls.Add(_projectsStatusLabel, 0, 2);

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
            RowCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var topBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 10)
        };
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var selectorLabel = new LabelControl
        {
            Text = "Proje Seçimi:",
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 7, 8, 0)
        };
        selectorLabel.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        _knowledgeProjectLookUp.Dock = DockStyle.Fill;
        _knowledgeProjectLookUp.Margin = new Padding(0, 2, 12, 0);
        _knowledgeProjectLookUp.EditValueChanged += OnKnowledgeProjectChanged;

        var actionButtons = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0)
        };
        actionButtons.Controls.Add(_addKnowledgeButton);
        actionButtons.Controls.Add(_editKnowledgeButton);
        actionButtons.Controls.Add(_deleteKnowledgeButton);

        topBar.Controls.Add(selectorLabel, 0, 0);
        topBar.Controls.Add(_knowledgeProjectLookUp, 1, 0);
        topBar.Controls.Add(actionButtons, 2, 0);

        ConfigureReadOnlyGrid(_knowledgeGridView);
        _knowledgeGridView.Columns.AddRange(new[]
        {
            CreateColumn(nameof(KnowledgeItem.Title), "Başlık", 200, 0),
            CreateColumn(nameof(KnowledgeItem.Category), "Kategori", 110, 1),
            CreateColumn(nameof(KnowledgeItem.Content), "İçerik", 430, 2),
            CreateDateColumn(nameof(KnowledgeItem.CreatedAt), "Oluşturulma (UTC)", 130, 3)
        });

        _knowledgeGridView.FocusedRowChanged += (_, _) => UpdateKnowledgeState();
        _knowledgeGridView.RowCountChanged += (_, _) => UpdateKnowledgeState();
        _knowledgeGridView.DoubleClick += OnKnowledgeGridDoubleClick;

        _addKnowledgeButton.Click += OnAddKnowledgeClick;
        _editKnowledgeButton.Click += OnEditKnowledgeClick;
        _deleteKnowledgeButton.Click += OnDeleteKnowledgeClick;

        layout.Controls.Add(topBar, 0, 0);
        layout.Controls.Add(_knowledgeGrid, 0, 1);
        layout.Controls.Add(_knowledgeStatusLabel, 0, 2);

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
            RowCount = 7
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var projectBar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 10)
        };
        projectBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        projectBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var projectLabel = new LabelControl
        {
            Text = "Proje Seçimi:",
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 7, 8, 0)
        };
        projectLabel.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        _aiProjectLookUp.Dock = DockStyle.Fill;
        _aiProjectLookUp.Margin = new Padding(0, 2, 0, 0);
        _aiProjectLookUp.EditValueChanged += OnAiProjectChanged;

        projectBar.Controls.Add(projectLabel, 0, 0);
        projectBar.Controls.Add(_aiProjectLookUp, 1, 0);

        var questionLabel = CreateSectionLabel("Soru");
        _aiQuestionMemo.Properties.NullValuePrompt = "Seçili proje hakkında sorunuzu yazın...";
        _aiQuestionMemo.Properties.NullValuePromptShowForEmptyValue = true;
        _aiQuestionMemo.Margin = new Padding(0, 2, 0, 10);

        var askBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, 10)
        };
        _askAiButton.Enabled = false;
        _askAiButton.ToolTip = "Yapay zekâ entegrasyonu Faz 3 kapsamında etkinleştirilecektir.";

        var phaseNoticeLabel = new LabelControl
        {
            Text = "AI soru-cevap işlevi Faz 3 (Ollama entegrasyonu) kapsamında etkinleştirilecektir.",
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(10, 8, 0, 0)
        };
        phaseNoticeLabel.Appearance.ForeColor = Color.DimGray;

        askBar.Controls.Add(_askAiButton);
        askBar.Controls.Add(phaseNoticeLabel);

        var answerLabel = CreateSectionLabel("Yanıt");
        _aiAnswerMemo.Properties.ReadOnly = true;
        _aiAnswerMemo.Properties.NullValuePrompt = "AI yanıtı burada salt okunur olarak görüntülenecektir.";
        _aiAnswerMemo.Properties.NullValuePromptShowForEmptyValue = true;
        _aiAnswerMemo.Margin = new Padding(0, 2, 0, 6);

        layout.Controls.Add(projectBar, 0, 0);
        layout.Controls.Add(questionLabel, 0, 1);
        layout.Controls.Add(_aiQuestionMemo, 0, 2);
        layout.Controls.Add(askBar, 0, 3);
        layout.Controls.Add(answerLabel, 0, 4);
        layout.Controls.Add(_aiAnswerMemo, 0, 5);
        layout.Controls.Add(_aiStatusLabel, 0, 6);

        panel.Controls.Add(layout);
        _aiTab.Controls.Add(panel);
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
            RefreshProjects(saved.Id);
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
            RefreshProjects(selected.Id);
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

        _aiAnswerMemo.Text = string.Empty;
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
        bool hasSelection = GetSelectedProject() is not null;
        _editProjectButton.Enabled = hasSelection;
        _deleteProjectButton.Enabled = hasSelection;

        _projectsStatusLabel.Text = _projects.Count == 0
            ? "Henüz kayıtlı proje yok. 'Yeni Proje' düğmesi ile ilk projeyi ekleyebilirsiniz."
            : $"Toplam {_projects.Count} proje kayıtlı.";
    }

    private void UpdateKnowledgeState()
    {
        Project? selectedProject = GetSelectedProjectFromSelector(_knowledgeProjectLookUp);
        bool hasProject = selectedProject is not null;
        bool hasKnowledgeSelection = hasProject && GetSelectedKnowledgeItem() is not null;

        _addKnowledgeButton.Enabled = hasProject;
        _editKnowledgeButton.Enabled = hasKnowledgeSelection;
        _deleteKnowledgeButton.Enabled = hasKnowledgeSelection;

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
        // AI functionality remains disabled until Phase 3.
        _askAiButton.Enabled = false;

        Project? selectedProject = GetSelectedProjectFromSelector(_aiProjectLookUp);
        _aiStatusLabel.Text = selectedProject is null
            ? "Proje seçilmedi. AI Asistan Faz 3 kapsamında etkinleştirilecektir."
            : $"Seçili proje: '{selectedProject.Name}'. AI Asistan Faz 3 kapsamında etkinleştirilecektir.";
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

    private static PanelControl CreateTabContainer()
    {
        return new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(12)
        };
    }

    private static SimpleButton CreateActionButton(string name, string text, int width)
    {
        return new SimpleButton
        {
            Name = name,
            Text = text,
            Width = width,
            Height = 32,
            Margin = new Padding(0, 0, 8, 0)
        };
    }

    private static LabelControl CreateStatusLabel(string name)
    {
        var label = new LabelControl
        {
            Name = name,
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 8, 0, 0)
        };
        label.Appearance.ForeColor = Color.DimGray;
        return label;
    }

    private static LabelControl CreateSectionLabel(string text)
    {
        var label = new LabelControl
        {
            Text = text,
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 2, 0, 2)
        };
        label.Appearance.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        return label;
    }

    private static LookUpEdit CreateProjectLookUp(string name)
    {
        var lookUp = new LookUpEdit { Name = name };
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

    private static void ConfigureReadOnlyGrid(GridView view)
    {
        view.OptionsBehavior.Editable = false;
        view.OptionsBehavior.ReadOnly = true;
        view.OptionsDetail.EnableMasterViewMode = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ColumnAutoWidth = true;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        view.OptionsCustomization.AllowQuickHideColumns = false;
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

    private static GridColumn CreateColumn(string fieldName, string caption, int width, int visibleIndex)
    {
        return new GridColumn
        {
            FieldName = fieldName,
            Caption = caption,
            Visible = true,
            VisibleIndex = visibleIndex,
            Width = width
        };
    }

    private static GridColumn CreateDateColumn(string fieldName, string caption, int width, int visibleIndex)
    {
        var column = CreateColumn(fieldName, caption, width, visibleIndex);
        column.DisplayFormat.FormatType = FormatType.DateTime;
        column.DisplayFormat.Format = CultureInfo.InvariantCulture;
        column.DisplayFormat.FormatString = "yyyy-MM-dd HH:mm";
        return column;
    }
}
