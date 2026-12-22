using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using ProjectBrainLite.Models;
using ProjectBrainLite.Services;

namespace ProjectBrainLite.Forms;

/// <summary>
/// Modal DevExpress dialog for creating or editing a <see cref="Project"/>.
/// </summary>
public class ProjectForm : XtraForm
{
    private readonly Project _workingProject;
    private readonly TextEdit _nameEdit;
    private readonly MemoEdit _descriptionEdit;
    private readonly TextEdit _technologiesEdit;
    private readonly TextEdit _githubUrlEdit;
    private readonly TextEdit _localPathEdit;
    private readonly SimpleButton _browseFolderButton;
    private readonly SimpleButton _browseFileButton;
    private readonly SimpleButton _saveButton;
    private readonly SimpleButton _cancelButton;

    /// <summary>
    /// Gets the validated <see cref="Project"/> populated from the form inputs.
    /// </summary>
    public Project ProjectData => _workingProject;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProjectForm"/> class.
    /// </summary>
    /// <param name="existingProject">
    /// Optional existing project to edit. When <see langword="null"/>, opens in create mode.
    /// </param>
    public ProjectForm(Project? existingProject = null)
    {
        bool isEditMode = existingProject is not null;

        _workingProject = isEditMode
            ? new Project
            {
                Id = existingProject!.Id,
                Name = existingProject.Name,
                Description = existingProject.Description,
                Technologies = existingProject.Technologies,
                GitHubUrl = existingProject.GitHubUrl,
                LocalPath = existingProject.LocalPath,
                CreatedAt = existingProject.CreatedAt
            }
            : new Project();

        string title = isEditMode ? "Proje Düzenle" : "Yeni Proje";
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(620, 445);
        BackColor = UiTheme.SurfaceWhite;

        PanelControl banner = UiTheme.CreateDialogBanner(title, UiTheme.CreateIcon("doc", Color.White, 20));

        var contentPanel = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(22, 18, 22, 18)
        };
        contentPanel.Appearance.BackColor = UiTheme.SurfaceWhite;
        contentPanel.Appearance.Options.UseBackColor = true;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 6,
            BackColor = UiTheme.SurfaceWhite
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

        _nameEdit = new TextEdit
        {
            Name = "txtProjectName",
            Dock = DockStyle.Fill,
            Text = _workingProject.Name,
            Margin = new Padding(0, 3, 0, 7)
        };
        _nameEdit.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        _nameEdit.Properties.NullValuePrompt = "Örn: E-Sağlık Danışmanı";
        _nameEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _descriptionEdit = new MemoEdit
        {
            Name = "txtProjectDescription",
            Dock = DockStyle.Fill,
            Text = _workingProject.Description.Replace("\r\n", "\n").Replace("\n", Environment.NewLine),
            Margin = new Padding(0, 3, 0, 10)
        };
        _descriptionEdit.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        _descriptionEdit.Properties.NullValuePrompt = "Projenin amacını ve özetini yazın...";
        _descriptionEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _technologiesEdit = new TextEdit
        {
            Name = "txtProjectTechnologies",
            Dock = DockStyle.Fill,
            Text = _workingProject.Technologies,
            Margin = new Padding(0, 3, 0, 7)
        };
        _technologiesEdit.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        _technologiesEdit.Properties.NullValuePrompt = "Örn: C#, .NET 10, WinForms, DevExpress, SQLite";
        _technologiesEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _githubUrlEdit = new TextEdit
        {
            Name = "txtProjectGitHubUrl",
            Dock = DockStyle.Fill,
            Text = _workingProject.GitHubUrl ?? string.Empty,
            Margin = new Padding(0, 3, 0, 7)
        };
        _githubUrlEdit.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        _githubUrlEdit.Properties.NullValuePrompt = "https://github.com/kullanici/proje";
        _githubUrlEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _localPathEdit = new TextEdit
        {
            Name = "txtProjectLocalPath",
            Dock = DockStyle.Fill,
            Text = _workingProject.LocalPath ?? string.Empty,
            Margin = new Padding(0, 3, 6, 7)
        };
        _localPathEdit.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.2F);
        _localPathEdit.Properties.NullValuePrompt = "Bilgisayardan proje klasörü veya dosyası seçin...";
        _localPathEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _browseFolderButton = UiTheme.CreateSecondaryButton("btnBrowseProjectFolder", "Klasör", 74);
        _browseFolderButton.Height = 30;
        _browseFolderButton.Margin = new Padding(0, 2, 6, 0);
        _browseFolderButton.Click += OnBrowseFolderClick;

        _browseFileButton = UiTheme.CreateSecondaryButton("btnBrowseProjectFile", "Dosya", 68);
        _browseFileButton.Height = 30;
        _browseFileButton.Margin = new Padding(0, 2, 0, 0);
        _browseFileButton.Click += OnBrowseFileClick;

        var pathRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = UiTheme.SurfaceWhite,
            Margin = new Padding(0)
        };
        pathRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pathRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pathRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pathRow.Controls.Add(_localPathEdit, 0, 0);
        pathRow.Controls.Add(_browseFolderButton, 1, 0);
        pathRow.Controls.Add(_browseFileButton, 2, 0);

        _saveButton = UiTheme.CreatePrimaryButton(
            "btnSaveProject",
            "Kaydet",
            110,
            UiTheme.CreateIcon("save", Color.White, 15));
        _saveButton.Margin = new Padding(0, 6, 8, 0);
        _saveButton.Click += OnSaveClick;

        _cancelButton = UiTheme.CreateSecondaryButton("btnCancelProject", "İptal", 98);
        _cancelButton.Margin = new Padding(0, 6, 0, 0);
        _cancelButton.DialogResult = DialogResult.Cancel;

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = UiTheme.SurfaceWhite,
            Margin = new Padding(0)
        };
        buttonPanel.Controls.Add(_cancelButton);
        buttonPanel.Controls.Add(_saveButton);

        layout.Controls.Add(UiTheme.CreateFieldLabel("Proje Adı", required: true), 0, 0);
        layout.Controls.Add(_nameEdit, 1, 0);
        layout.Controls.Add(UiTheme.CreateFieldLabel("Açıklama"), 0, 1);
        layout.Controls.Add(_descriptionEdit, 1, 1);
        layout.Controls.Add(UiTheme.CreateFieldLabel("Teknolojiler"), 0, 2);
        layout.Controls.Add(_technologiesEdit, 1, 2);
        layout.Controls.Add(UiTheme.CreateFieldLabel("GitHub URL"), 0, 3);
        layout.Controls.Add(_githubUrlEdit, 1, 3);
        layout.Controls.Add(UiTheme.CreateFieldLabel("Proje Dosyası"), 0, 4);
        layout.Controls.Add(pathRow, 1, 4);
        layout.Controls.Add(buttonPanel, 0, 5);
        layout.SetColumnSpan(buttonPanel, 2);

        contentPanel.Controls.Add(layout);
        Controls.Add(contentPanel);
        Controls.Add(banner);

        AcceptButton = _saveButton;
        CancelButton = _cancelButton;
    }

    /// <summary>
    /// Populates and validates the working <see cref="Project"/> from current form values.
    /// </summary>
    /// <param name="errorMessage">Receives the Turkish validation error message if validation fails.</param>
    /// <returns><see langword="true"/> when inputs are valid; otherwise, <see langword="false"/>.</returns>
    public bool TryApplyInputs(out string? errorMessage)
    {
        _workingProject.Name = _nameEdit.Text;
        _workingProject.Description = _descriptionEdit.Text;
        _workingProject.Technologies = _technologiesEdit.Text;
        _workingProject.GitHubUrl = _githubUrlEdit.Text;
        _workingProject.LocalPath = _localPathEdit.Text;

        try
        {
            _workingProject.Validate();
            errorMessage = null;
            return true;
        }
        catch (ValidationException ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }

    private void OnBrowseFolderClick(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Proje klasörünü seçin",
            UseDescriptionForTitle = true,
            ShowNewFolderButton = false
        };

        if (!string.IsNullOrWhiteSpace(_localPathEdit.Text) && Directory.Exists(_localPathEdit.Text))
        {
            dialog.SelectedPath = _localPathEdit.Text;
        }

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _localPathEdit.Text = dialog.SelectedPath;
            if (string.IsNullOrWhiteSpace(_nameEdit.Text))
            {
                _nameEdit.Text = Path.GetFileName(dialog.SelectedPath.TrimEnd(Path.DirectorySeparatorChar));
            }

            (string detectedDescription, string detectedTechnologies) = ProjectFileReader.InspectProjectMetadata(dialog.SelectedPath);
            if (string.IsNullOrWhiteSpace(_descriptionEdit.Text) && !string.IsNullOrWhiteSpace(detectedDescription))
            {
                _descriptionEdit.Text = detectedDescription;
            }

            if (string.IsNullOrWhiteSpace(_technologiesEdit.Text) && !string.IsNullOrWhiteSpace(detectedTechnologies))
            {
                _technologiesEdit.Text = detectedTechnologies;
            }
        }
    }

    private void OnBrowseFileClick(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Proje dosyasını seçin",
            Filter = "Proje ve Metin Dosyaları (*.md;*.txt;*.cs;*.py;*.js;*.ts;*.json;*.xml;*.csproj;*.sln;*.html;*.sql)|*.md;*.txt;*.cs;*.py;*.js;*.ts;*.json;*.xml;*.csproj;*.sln;*.html;*.sql|Tüm Dosyalar (*.*)|*.*",
            CheckFileExists = true
        };

        if (!string.IsNullOrWhiteSpace(_localPathEdit.Text))
        {
            string? initialDir = Directory.Exists(_localPathEdit.Text)
                ? _localPathEdit.Text
                : Path.GetDirectoryName(_localPathEdit.Text);
            if (!string.IsNullOrWhiteSpace(initialDir) && Directory.Exists(initialDir))
            {
                dialog.InitialDirectory = initialDir;
            }
        }

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _localPathEdit.Text = dialog.FileName;
        }
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        if (!TryApplyInputs(out string? errorMessage))
        {
            XtraMessageBox.Show(
                this,
                errorMessage,
                "Doğrulama Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            if (string.IsNullOrWhiteSpace(_nameEdit.Text))
            {
                _nameEdit.Focus();
            }
            else
            {
                _githubUrlEdit.Focus();
            }

            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
