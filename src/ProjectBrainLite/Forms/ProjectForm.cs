using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ProjectBrainLite.Models;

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
                CreatedAt = existingProject.CreatedAt
            }
            : new Project();

        Text = isEditMode ? "Proje Düzenle" : "Yeni Proje";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(540, 390);

        var rootPanel = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
            Padding = new Padding(16)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 9
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _nameEdit = new TextEdit
        {
            Name = "txtProjectName",
            Dock = DockStyle.Fill,
            Text = _workingProject.Name,
            Margin = new Padding(0, 2, 0, 10)
        };
        _nameEdit.Properties.NullValuePrompt = "Örn: Project Brain Lite";
        _nameEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _descriptionEdit = new MemoEdit
        {
            Name = "txtProjectDescription",
            Dock = DockStyle.Fill,
            Text = _workingProject.Description,
            Margin = new Padding(0, 2, 0, 10)
        };
        _descriptionEdit.Properties.NullValuePrompt = "Projenin amacını ve özetini yazın...";
        _descriptionEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _technologiesEdit = new TextEdit
        {
            Name = "txtProjectTechnologies",
            Dock = DockStyle.Fill,
            Text = _workingProject.Technologies,
            Margin = new Padding(0, 2, 0, 10)
        };
        _technologiesEdit.Properties.NullValuePrompt = "Örn: C#, .NET 10, WinForms, SQLite";
        _technologiesEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _githubUrlEdit = new TextEdit
        {
            Name = "txtProjectGitHubUrl",
            Dock = DockStyle.Fill,
            Text = _workingProject.GitHubUrl ?? string.Empty,
            Margin = new Padding(0, 2, 0, 14)
        };
        _githubUrlEdit.Properties.NullValuePrompt = "https://github.com/kullanici/proje";
        _githubUrlEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _saveButton = new SimpleButton
        {
            Name = "btnSaveProject",
            Text = "Kaydet",
            Width = 105,
            Height = 32
        };
        _saveButton.Click += OnSaveClick;

        _cancelButton = new SimpleButton
        {
            Name = "btnCancelProject",
            Text = "İptal",
            Width = 95,
            Height = 32,
            DialogResult = DialogResult.Cancel
        };

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0)
        };
        buttonPanel.Controls.Add(_cancelButton);
        buttonPanel.Controls.Add(_saveButton);

        layout.Controls.Add(CreateFieldLabel("Proje Adı *"), 0, 0);
        layout.Controls.Add(_nameEdit, 0, 1);
        layout.Controls.Add(CreateFieldLabel("Açıklama"), 0, 2);
        layout.Controls.Add(_descriptionEdit, 0, 3);
        layout.Controls.Add(CreateFieldLabel("Teknolojiler"), 0, 4);
        layout.Controls.Add(_technologiesEdit, 0, 5);
        layout.Controls.Add(CreateFieldLabel("GitHub URL (İsteğe bağlı)"), 0, 6);
        layout.Controls.Add(_githubUrlEdit, 0, 7);
        layout.Controls.Add(buttonPanel, 0, 8);

        rootPanel.Controls.Add(layout);
        Controls.Add(rootPanel);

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

    private static LabelControl CreateFieldLabel(string text)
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
}
