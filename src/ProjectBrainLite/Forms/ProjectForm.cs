using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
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

        string title = isEditMode ? "Proje Düzenle" : "Yeni Proje";
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(580, 390);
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
            RowCount = 5,
            BackColor = UiTheme.SurfaceWhite
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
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
            Margin = new Padding(0, 3, 0, 10)
        };
        _githubUrlEdit.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        _githubUrlEdit.Properties.NullValuePrompt = "https://github.com/kullanici/proje";
        _githubUrlEdit.Properties.NullValuePromptShowForEmptyValue = true;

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
        layout.Controls.Add(buttonPanel, 0, 4);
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
}
