using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using Microsoft.Data.Sqlite;
using ProjectBrainLite.Data;
using ProjectBrainLite.Forms;
using ProjectBrainLite.Models;
using ProjectBrainLite.Services;

namespace ProjectBrainLite.Tests;

/// <summary>
/// Automated STA WinForms UI verification tests for DevExpress forms, CRUD refresh, AI state, and PDF button states.
/// </summary>
public class UiWorkflowTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly string _databasePath;

    /// <summary>
    /// Prepares an isolated temporary SQLite database for each UI test.
    /// </summary>
    public UiWorkflowTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "ProjectBrainLiteUiTests", Guid.NewGuid().ToString("N"));
        _databasePath = Path.Combine(_tempDirectory, "ui-test.db");
        DatabaseInitializer.Initialize(_databasePath);
    }

    /// <summary>
    /// Cleans up temporary SQLite database files after each test.
    /// </summary>
    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }

    [Fact]
    public void MainForm_EmptyDatabase_ShowsThreeTurkishTabsAndDisablesSelectionActions()
    {
        RunOnStaThread(() =>
        {
            var projectRepo = new Repository<Project>(_databasePath);
            var knowledgeRepo = new Repository<KnowledgeItem>(_databasePath);
            var stubAi = new StubAiService(new[] { "qwen2.5:1.5b" });

            using var form = new MainForm(projectRepo, knowledgeRepo, stubAi);
            form.Show();
            Application.DoEvents();

            var tabControl = FindControl<XtraTabControl>(form, "tabMain");
            Assert.Equal(3, tabControl.TabPages.Count);
            Assert.Equal("Projeler", tabControl.TabPages[0].Text);
            Assert.Equal("Proje Bilgileri", tabControl.TabPages[1].Text);
            Assert.Equal("AI Asistan", tabControl.TabPages[2].Text);

            Assert.True(FindControl<SimpleButton>(form, "btnNewProject").Enabled);
            Assert.False(FindControl<SimpleButton>(form, "btnEditProject").Enabled);
            Assert.False(FindControl<SimpleButton>(form, "btnDeleteProject").Enabled);
            Assert.False(FindControl<SimpleButton>(form, "btnExportPdf").Enabled);

            Assert.False(FindControl<SimpleButton>(form, "btnAddKnowledge").Enabled);
            Assert.False(FindControl<SimpleButton>(form, "btnEditKnowledge").Enabled);
            Assert.False(FindControl<SimpleButton>(form, "btnDeleteKnowledge").Enabled);

            var askButton = FindControl<SimpleButton>(form, "btnAskAi");
            var answerMemo = FindControl<MemoEdit>(form, "memoAiAnswer");
            Assert.False(askButton.Enabled);
            Assert.True(answerMemo.Properties.ReadOnly);

            form.Close();
        });
    }

    [Fact]
    public void MainForm_ProjectAndKnowledgeWorkflow_RefreshesGridsAndIsolatesByProject()
    {
        RunOnStaThread(() =>
        {
            var projectRepo = new Repository<Project>(_databasePath);
            var knowledgeRepo = new Repository<KnowledgeItem>(_databasePath);
            var stubAi = new StubAiService(new[] { "qwen2.5:1.5b" });

            Project projectA = projectRepo.Add(new Project
            {
                Name = "Alfa Servis",
                Description = "Mikroservis çekirdeği",
                Technologies = "C#, .NET 10",
                GitHubUrl = "https://github.com/example/alfa"
            });
            Project projectB = projectRepo.Add(new Project
            {
                Name = "Beta İstemci",
                Description = "Masaüstü uygulaması",
                Technologies = "WinForms, DevExpress"
            });

            knowledgeRepo.Add(new KnowledgeItem
            {
                ProjectId = projectA.Id,
                Title = "Alfa Kurulum",
                Category = "Kurulum",
                Content = "dotnet build çalıştırın."
            });
            knowledgeRepo.Add(new KnowledgeItem
            {
                ProjectId = projectB.Id,
                Title = "Beta Mimari",
                Category = "Mimari",
                Content = "Üç sekmeli WinForms yapısı."
            });

            using var form = new MainForm(projectRepo, knowledgeRepo, stubAi);
            form.Show();
            Application.DoEvents();

            var projectsGrid = FindControl<GridControl>(form, "gridProjects");
            var projectsView = (GridView)projectsGrid.MainView;
            Assert.Equal(2, projectsView.DataRowCount);
            Assert.True(FindControl<SimpleButton>(form, "btnEditProject").Enabled);
            Assert.True(FindControl<SimpleButton>(form, "btnDeleteProject").Enabled);
            Assert.True(FindControl<SimpleButton>(form, "btnExportPdf").Enabled);

            var knowledgeLookUp = FindControl<LookUpEdit>(form, "lkpKnowledgeProject");
            var knowledgeGrid = FindControl<GridControl>(form, "gridKnowledge");
            var knowledgeView = (GridView)knowledgeGrid.MainView;

            knowledgeLookUp.EditValue = projectA.Id;
            Application.DoEvents();
            Assert.Equal(1, knowledgeView.DataRowCount);
            Assert.Equal("Alfa Kurulum", knowledgeView.GetRowCellValue(0, nameof(KnowledgeItem.Title)));
            Assert.True(FindControl<SimpleButton>(form, "btnAddKnowledge").Enabled);
            Assert.True(FindControl<SimpleButton>(form, "btnEditKnowledge").Enabled);
            Assert.True(FindControl<SimpleButton>(form, "btnDeleteKnowledge").Enabled);

            knowledgeLookUp.EditValue = projectB.Id;
            Application.DoEvents();
            Assert.Equal(1, knowledgeView.DataRowCount);
            Assert.Equal("Beta Mimari", knowledgeView.GetRowCellValue(0, nameof(KnowledgeItem.Title)));

            var aiLookUp = FindControl<LookUpEdit>(form, "lkpAiProject");
            var aiAnswer = FindControl<MemoEdit>(form, "memoAiAnswer");
            aiLookUp.EditValue = projectA.Id;
            aiAnswer.Text = "Önceki yanıt";
            aiLookUp.EditValue = projectB.Id;
            Application.DoEvents();
            Assert.Equal(string.Empty, aiAnswer.Text);
            Assert.True(FindControl<SimpleButton>(form, "btnAskAi").Enabled);

            projectRepo.Delete(projectB.Id);
            form.RefreshProjects();
            Application.DoEvents();
            Assert.Equal(1, projectsView.DataRowCount);
            Assert.Equal(projectA.Id, knowledgeLookUp.EditValue);
            Assert.Equal("Alfa Kurulum", knowledgeView.GetRowCellValue(0, nameof(KnowledgeItem.Title)));

            form.Close();
        });
    }

    [Fact]
    public void MainForm_SwitchingProjectDuringPendingAiRequest_PreventsStaleResponse()
    {
        RunOnStaThread(() =>
        {
            var projectRepo = new Repository<Project>(_databasePath);
            var knowledgeRepo = new Repository<KnowledgeItem>(_databasePath);

            Project projectA = projectRepo.Add(new Project { Name = "Proje A" });
            Project projectB = projectRepo.Add(new Project { Name = "Proje B" });

            var tcs = new TaskCompletionSource<string>();
            var stubAi = new StubAiService(new[] { "qwen2.5:1.5b" }, (_, _, _, token) =>
            {
                token.Register(() => tcs.TrySetCanceled(token));
                return tcs.Task;
            });

            using var form = new MainForm(projectRepo, knowledgeRepo, stubAi);
            form.Show();
            Application.DoEvents();

            var aiLookUp = FindControl<LookUpEdit>(form, "lkpAiProject");
            var aiQuestion = FindControl<MemoEdit>(form, "memoAiQuestion");
            var aiAnswer = FindControl<MemoEdit>(form, "memoAiAnswer");

            aiLookUp.EditValue = projectA.Id;
            aiQuestion.Text = "Proje A hakkında bilgi ver";
            Application.DoEvents();

            Task askTask = form.AskCurrentQuestionAsync();
            Application.DoEvents();

            // Switch to Project B before Project A finishes responding.
            aiLookUp.EditValue = projectB.Id;
            Application.DoEvents();
            tcs.TrySetResult("Eski Proje A yanıtı");

            DateTime deadline = DateTime.UtcNow.AddSeconds(2);
            while (!askTask.IsCompleted && DateTime.UtcNow < deadline)
            {
                Application.DoEvents();
                Thread.Sleep(15);
            }

            Assert.True(askTask.IsCompleted);
            Assert.Equal(string.Empty, aiAnswer.Text);

            form.Close();
        });
    }

    [Fact]
    public void ProjectForm_ValidatesTurkishRulesAndPopulatesProjectData()
    {
        RunOnStaThread(() =>
        {
            using var form = new ProjectForm();
            var nameEdit = FindControl<TextEdit>(form, "txtProjectName");
            var descriptionEdit = FindControl<MemoEdit>(form, "txtProjectDescription");
            var techEdit = FindControl<TextEdit>(form, "txtProjectTechnologies");
            var urlEdit = FindControl<TextEdit>(form, "txtProjectGitHubUrl");

            nameEdit.Text = "   ";
            Assert.False(form.TryApplyInputs(out string? blankNameError));
            Assert.Contains("Proje adı", blankNameError);

            nameEdit.Text = "Proje X";
            urlEdit.Text = "ftp://invalid.example";
            Assert.False(form.TryApplyInputs(out string? urlError));
            Assert.Contains("HTTP", urlError);

            descriptionEdit.Text = "Test açıklaması";
            techEdit.Text = "C#, SQLite";
            urlEdit.Text = "https://github.com/alaamadii/YMH219-finalProject";
            Assert.True(form.TryApplyInputs(out string? okError));
            Assert.Null(okError);
            Assert.Equal("Proje X", form.ProjectData.Name);
            Assert.Equal("https://github.com/alaamadii/YMH219-finalProject", form.ProjectData.GitHubUrl);
        });
    }

    [Fact]
    public void KnowledgeForm_ValidatesTurkishRulesAndListsAllowedCategories()
    {
        RunOnStaThread(() =>
        {
            using var form = new KnowledgeForm(1, "Örnek Proje");
            var titleEdit = FindControl<TextEdit>(form, "txtKnowledgeTitle");
            var categoryCombo = FindControl<ComboBoxEdit>(form, "cmbKnowledgeCategory");
            var contentEdit = FindControl<MemoEdit>(form, "txtKnowledgeContent");

            Assert.Equal(4, categoryCombo.Properties.Items.Count);
            Assert.Contains("Kurulum", categoryCombo.Properties.Items.Cast<string>());
            Assert.Contains("Mimari", categoryCombo.Properties.Items.Cast<string>());
            Assert.Contains("Veritabanı", categoryCombo.Properties.Items.Cast<string>());
            Assert.Contains("Diğer", categoryCombo.Properties.Items.Cast<string>());

            titleEdit.Text = "";
            contentEdit.Text = "İçerik";
            Assert.False(form.TryApplyInputs(out string? blankTitleError));
            Assert.Contains("başlığı", blankTitleError);

            titleEdit.Text = "Veritabanı Şeması";
            categoryCombo.EditValue = "Veritabanı";
            contentEdit.Text = "   ";
            Assert.False(form.TryApplyInputs(out string? blankContentError));
            Assert.Contains("içeriği", blankContentError);

            contentEdit.Text = "Projects ve KnowledgeItems tabloları SQLite üzerinde saklanır.";
            Assert.True(form.TryApplyInputs(out string? okError));
            Assert.Null(okError);
            Assert.Equal("Veritabanı Şeması", form.KnowledgeData.Title);
            Assert.Equal("Veritabanı", form.KnowledgeData.Category);
        });
    }

    private static TControl FindControl<TControl>(Control root, string name) where TControl : Control
    {
        Control[] matches = root.Controls.Find(name, searchAllChildren: true);
        Assert.NotEmpty(matches);
        return Assert.IsType<TControl>(matches[0]);
    }

    private static void RunOnStaThread(Action action)
    {
        Exception? captured = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                captured = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (captured is not null)
        {
            throw new Exception("STA UI test failed.", captured);
        }
    }

    private sealed class StubAiService : IAiService
    {
        private readonly List<string> _models;
        private readonly Func<Project, List<KnowledgeItem>, string, CancellationToken, Task<string>>? _askHandler;

        public StubAiService(
            IEnumerable<string> models,
            Func<Project, List<KnowledgeItem>, string, CancellationToken, Task<string>>? askHandler = null)
        {
            _models = models.ToList();
            SelectedModel = _models.FirstOrDefault() ?? string.Empty;
            _askHandler = askHandler;
        }

        public string Endpoint => OllamaAiService.DefaultEndpoint;

        public string SelectedModel { get; set; }

        public Task<List<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_models.ToList());
        }

        public Task<string> AskAsync(
            Project project,
            List<KnowledgeItem> knowledgeItems,
            string question,
            CancellationToken cancellationToken = default)
        {
            if (_askHandler is not null)
            {
                return _askHandler(project, knowledgeItems, question, cancellationToken);
            }

            return Task.FromResult($"Yanıt: {project.Name}");
        }
    }
}
