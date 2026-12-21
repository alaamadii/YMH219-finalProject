using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using ProjectBrainLite.Models;

namespace ProjectBrainLite.Forms;

/// <summary>
/// Modal DevExpress dialog for creating or editing a <see cref="KnowledgeItem"/>.
/// </summary>
public class KnowledgeForm : XtraForm
{
    private readonly KnowledgeItem _workingItem;
    private readonly TextEdit _titleEdit;
    private readonly ComboBoxEdit _categoryComboBox;
    private readonly MemoEdit _contentEdit;
    private readonly SimpleButton _saveButton;
    private readonly SimpleButton _cancelButton;

    /// <summary>
    /// Gets the validated <see cref="KnowledgeItem"/> populated from the form inputs.
    /// </summary>
    public KnowledgeItem KnowledgeData => _workingItem;

    /// <summary>
    /// Initializes a new instance of the <see cref="KnowledgeForm"/> class.
    /// </summary>
    /// <param name="projectId">Identifier of the owning project.</param>
    /// <param name="projectName">Display name of the owning project.</param>
    /// <param name="existingItem">
    /// Optional existing knowledge entry to edit. When <see langword="null"/>, opens in create mode.
    /// </param>
    public KnowledgeForm(int projectId, string projectName, KnowledgeItem? existingItem = null)
    {
        bool isEditMode = existingItem is not null;

        _workingItem = isEditMode
            ? new KnowledgeItem
            {
                Id = existingItem!.Id,
                ProjectId = existingItem.ProjectId,
                Title = existingItem.Title,
                Category = existingItem.Category,
                Content = existingItem.Content,
                CreatedAt = existingItem.CreatedAt
            }
            : new KnowledgeItem
            {
                ProjectId = projectId,
                Category = KnowledgeItem.AllowedCategories[0]
            };

        string title = isEditMode ? "Bilgi Düzenle" : "Bilgi Ekle";
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(580, 420);
        BackColor = UiTheme.SurfaceWhite;

        PanelControl banner = UiTheme.CreateDialogBanner(title, UiTheme.CreateIcon("doc", Color.White, 20));

        var contentPanel = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(22, 16, 22, 18)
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
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));

        var projectHeaderLabel = new LabelControl
        {
            Name = "lblSelectedProject",
            Text = projectName,
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 6, 0, 4)
        };
        projectHeaderLabel.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F, FontStyle.Bold);
        projectHeaderLabel.Appearance.ForeColor = UiTheme.NavActiveText;

        _titleEdit = new TextEdit
        {
            Name = "txtKnowledgeTitle",
            Dock = DockStyle.Fill,
            Text = _workingItem.Title,
            Margin = new Padding(0, 3, 0, 7)
        };
        _titleEdit.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        _titleEdit.Properties.NullValuePrompt = "Örn: Kurulum Adımları";
        _titleEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _categoryComboBox = new ComboBoxEdit
        {
            Name = "cmbKnowledgeCategory",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 3, 0, 7)
        };
        _categoryComboBox.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        _categoryComboBox.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _categoryComboBox.Properties.Items.AddRange(KnowledgeItem.AllowedCategories.ToArray());
        _categoryComboBox.EditValue = KnowledgeItem.IsValidCategory(_workingItem.Category)
            ? _workingItem.Category
            : KnowledgeItem.AllowedCategories[0];

        _contentEdit = new MemoEdit
        {
            Name = "txtKnowledgeContent",
            Dock = DockStyle.Fill,
            Text = _workingItem.Content.Replace("\r\n", "\n").Replace("\n", Environment.NewLine),
            Margin = new Padding(0, 3, 0, 10)
        };
        _contentEdit.Properties.Appearance.Font = new Font(UiTheme.FontFamilyName, 9.5F);
        _contentEdit.Properties.NullValuePrompt = "Proje bilgi içeriğini detaylı şekilde yazın...";
        _contentEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _saveButton = UiTheme.CreatePrimaryButton(
            "btnSaveKnowledge",
            "Kaydet",
            110,
            UiTheme.CreateIcon("save", Color.White, 15));
        _saveButton.Margin = new Padding(0, 6, 8, 0);
        _saveButton.Click += OnSaveClick;

        _cancelButton = UiTheme.CreateSecondaryButton("btnCancelKnowledge", "İptal", 98);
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

        layout.Controls.Add(UiTheme.CreateFieldLabel("Proje"), 0, 0);
        layout.Controls.Add(projectHeaderLabel, 1, 0);
        layout.Controls.Add(UiTheme.CreateFieldLabel("Başlık", required: true), 0, 1);
        layout.Controls.Add(_titleEdit, 1, 1);
        layout.Controls.Add(UiTheme.CreateFieldLabel("Kategori", required: true), 0, 2);
        layout.Controls.Add(_categoryComboBox, 1, 2);
        layout.Controls.Add(UiTheme.CreateFieldLabel("İçerik", required: true), 0, 3);
        layout.Controls.Add(_contentEdit, 1, 3);
        layout.Controls.Add(buttonPanel, 0, 4);
        layout.SetColumnSpan(buttonPanel, 2);

        contentPanel.Controls.Add(layout);
        Controls.Add(contentPanel);
        Controls.Add(banner);

        AcceptButton = _saveButton;
        CancelButton = _cancelButton;
    }

    /// <summary>
    /// Populates and validates the working <see cref="KnowledgeItem"/> from current form values.
    /// </summary>
    /// <param name="errorMessage">Receives the Turkish validation error message if validation fails.</param>
    /// <returns><see langword="true"/> when inputs are valid; otherwise, <see langword="false"/>.</returns>
    public bool TryApplyInputs(out string? errorMessage)
    {
        _workingItem.Title = _titleEdit.Text;
        _workingItem.Category = _categoryComboBox.EditValue?.ToString() ?? string.Empty;
        _workingItem.Content = _contentEdit.Text;

        try
        {
            _workingItem.Validate();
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

            if (string.IsNullOrWhiteSpace(_titleEdit.Text))
            {
                _titleEdit.Focus();
            }
            else if (string.IsNullOrWhiteSpace(_categoryComboBox.Text))
            {
                _categoryComboBox.Focus();
            }
            else
            {
                _contentEdit.Focus();
            }

            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
