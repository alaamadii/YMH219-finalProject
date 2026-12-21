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

        Text = isEditMode ? "Bilgi Düzenle" : "Bilgi Ekle";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(560, 420);

        var rootPanel = new PanelControl
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(16)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 8
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var projectHeaderLabel = new LabelControl
        {
            Name = "lblSelectedProject",
            Text = $"Proje: {projectName}",
            AutoSizeMode = LabelAutoSizeMode.Default,
            Margin = new Padding(0, 0, 0, 12)
        };
        projectHeaderLabel.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        _titleEdit = new TextEdit
        {
            Name = "txtKnowledgeTitle",
            Dock = DockStyle.Fill,
            Text = _workingItem.Title,
            Margin = new Padding(0, 2, 0, 10)
        };
        _titleEdit.Properties.NullValuePrompt = "Örn: Geliştirme Ortamı Kurulumu";
        _titleEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _categoryComboBox = new ComboBoxEdit
        {
            Name = "cmbKnowledgeCategory",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 2, 0, 10)
        };
        _categoryComboBox.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _categoryComboBox.Properties.Items.AddRange(KnowledgeItem.AllowedCategories.ToArray());
        _categoryComboBox.EditValue = KnowledgeItem.IsValidCategory(_workingItem.Category)
            ? _workingItem.Category
            : KnowledgeItem.AllowedCategories[0];

        _contentEdit = new MemoEdit
        {
            Name = "txtKnowledgeContent",
            Dock = DockStyle.Fill,
            Text = _workingItem.Content,
            Margin = new Padding(0, 2, 0, 14)
        };
        _contentEdit.Properties.NullValuePrompt = "Proje bilgi içeriğini detaylı şekilde yazın...";
        _contentEdit.Properties.NullValuePromptShowForEmptyValue = true;

        _saveButton = new SimpleButton
        {
            Name = "btnSaveKnowledge",
            Text = "Kaydet",
            Width = 105,
            Height = 32
        };
        _saveButton.Click += OnSaveClick;

        _cancelButton = new SimpleButton
        {
            Name = "btnCancelKnowledge",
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

        layout.Controls.Add(projectHeaderLabel, 0, 0);
        layout.Controls.Add(CreateFieldLabel("Başlık *"), 0, 1);
        layout.Controls.Add(_titleEdit, 0, 2);
        layout.Controls.Add(CreateFieldLabel("Kategori *"), 0, 3);
        layout.Controls.Add(_categoryComboBox, 0, 4);
        layout.Controls.Add(CreateFieldLabel("İçerik *"), 0, 5);
        layout.Controls.Add(_contentEdit, 0, 6);
        layout.Controls.Add(buttonPanel, 0, 7);

        rootPanel.Controls.Add(layout);
        Controls.Add(rootPanel);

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
