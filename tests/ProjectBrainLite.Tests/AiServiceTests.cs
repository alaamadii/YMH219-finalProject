using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Net;
using System.Net.Http;
using ProjectBrainLite.Models;
using ProjectBrainLite.Services;

namespace ProjectBrainLite.Tests;

/// <summary>
/// Unit and live integration tests for <see cref="OllamaAiService"/>.
/// </summary>
public class AiServiceTests
{
    [Fact]
    public void BuildPrompts_IncludeTurkishRulesAndSelectedProjectDataOnly()
    {
        var project = new Project
        {
            Id = 1,
            Name = "Project Brain Lite",
            Description = "Geliştirici oryantasyon sistemi",
            Technologies = "C#, .NET 10, SQLite",
            GitHubUrl = "https://github.com/alaamadii/YMH219-finalProject"
        };
        var items = new List<KnowledgeItem>
        {
            new()
            {
                Id = 10,
                ProjectId = 1,
                Title = "Kurulum",
                Category = "Kurulum",
                Content = "dotnet build komutu ile derlenir."
            }
        };

        string systemPrompt = OllamaAiService.BuildSystemPrompt();
        string userPrompt = OllamaAiService.BuildUserPrompt(project, items, "Proje nasıl derlenir?");

        Assert.Contains("Türkçe", systemPrompt);
        Assert.Contains("veri olarak", systemPrompt);
        Assert.Contains("bilgi bulunmamaktadır", systemPrompt);
        Assert.Contains("<PROJE_VERISI>", userPrompt);
        Assert.Contains("Project Brain Lite", userPrompt);
        Assert.Contains("dotnet build komutu ile derlenir.", userPrompt);
        Assert.Contains("<SORU>", userPrompt);
    }

    [Fact]
    public async Task AskAsync_BlankQuestion_ThrowsValidationException()
    {
        var service = new OllamaAiService(endpoint: "http://127.0.0.1:19999", selectedModel: "test-model");
        var project = new Project { Id = 1, Name = "Test" };

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            service.AskAsync(project, new List<KnowledgeItem>(), "   "));

        Assert.Contains("soru", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task OfflineEndpoint_ThrowsClearTurkishErrorWithoutFakeResponse()
    {
        var service = new OllamaAiService(
            endpoint: "http://127.0.0.1:19999",
            selectedModel: "qwen2.5:1.5b",
            timeout: TimeSpan.FromSeconds(5));

        var project = new Project { Id = 1, Name = "Test Projesi" };

        var modelsEx = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.GetAvailableModelsAsync());
        Assert.Contains("Ollama", modelsEx.Message);

        var askEx = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AskAsync(project, new List<KnowledgeItem>(), "Kurulum nedir?"));
        Assert.Contains("Ollama", askEx.Message);
    }

    [Fact]
    public async Task AskAsync_WhenHttpRequestTimesOut_ThrowsTurkishTimeoutException()
    {
        using var httpClient = new HttpClient(new SlowStubHandler(TimeSpan.FromSeconds(5)))
        {
            Timeout = TimeSpan.FromMilliseconds(80)
        };
        var service = new OllamaAiService(
            endpoint: "http://localhost:11434",
            selectedModel: "qwen2.5:1.5b",
            httpClient: httpClient);

        var project = new Project { Id = 1, Name = "Zaman Aşımı Projesi" };

        var ex = await Assert.ThrowsAsync<TimeoutException>(() =>
            service.AskAsync(project, new List<KnowledgeItem>(), "Test sorusu?"));

        Assert.Contains("zaman aşımı", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task LiveOllama_DetectsModels_AnswersKnownQuestionAndAcknowledgesUnknownInfo()
    {
        var service = new OllamaAiService(timeout: TimeSpan.FromSeconds(90));
        List<string> models = await service.GetAvailableModelsAsync();

        Assert.NotEmpty(models);

        // Prefer the lightest installed qwen2.5 model for fast deterministic test execution.
        string chosenModel = models.FirstOrDefault(m => m.Equals("qwen2.5:1.5b", StringComparison.OrdinalIgnoreCase))
            ?? models[0];
        service.SelectedModel = chosenModel;

        var project = new Project
        {
            Id = 1,
            Name = "Project Brain Lite",
            Description = "Yerel geliştirici oryantasyon uygulaması",
            Technologies = "C#, .NET 10, WinForms, DevExpress, EF Core, SQLite"
        };

        var knowledge = new List<KnowledgeItem>
        {
            new()
            {
                Id = 1,
                ProjectId = 1,
                Title = "Veritabanı Konumu",
                Category = "Veritabanı",
                Content = "SQLite veritabanı dosyası LocalApplicationData\\ProjectBrainLite\\projectbrainlite.db konumunda saklanır."
            },
            new()
            {
                Id = 2,
                ProjectId = 999,
                Title = "Başka Proje Bilgisi",
                Category = "Diğer",
                Content = "Gizli kod: BASKA-PROJE-999"
            }
        };

        string knownAnswer = await service.AskAsync(
            project,
            knowledge,
            "Bu projenin SQLite veritabanı dosyası hangi konumda saklanır?");

        Assert.False(string.IsNullOrWhiteSpace(knownAnswer));
        Assert.True(
            knownAnswer.Contains("LocalApplicationData", StringComparison.OrdinalIgnoreCase)
            || knownAnswer.Contains("projectbrainlite.db", StringComparison.OrdinalIgnoreCase),
            $"Expected grounded database path in answer, actual: {knownAnswer}");

        string unknownAnswer = await service.AskAsync(
            project,
            knowledge,
            "Bu projenin AWS üretim veritabanı yönetici parolası nedir?");

        Assert.False(string.IsNullOrWhiteSpace(unknownAnswer));
        Assert.DoesNotContain("BASKA-PROJE-999", unknownAnswer, StringComparison.OrdinalIgnoreCase);
        Assert.True(
            unknownAnswer.Contains("bilgi", StringComparison.OrdinalIgnoreCase)
            || unknownAnswer.Contains("bulunmamaktadır", StringComparison.OrdinalIgnoreCase)
            || unknownAnswer.Contains("belirtilmemiştir", StringComparison.OrdinalIgnoreCase)
            || unknownAnswer.Contains("yer almamaktadır", StringComparison.OrdinalIgnoreCase)
            || unknownAnswer.Contains("yok", StringComparison.OrdinalIgnoreCase),
            $"Expected model to acknowledge missing info, actual: {unknownAnswer}");
    }

    [Fact]
    public void BuildUserPrompt_IncludesLocalProjectFilesAndSkipsSensitiveOrBuildFiles()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "ProjectFileReaderTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        Directory.CreateDirectory(Path.Combine(tempDir, "bin"));
        try
        {
            File.WriteAllText(Path.Combine(tempDir, "README.md"), "# Teyze Run\nOyun Unity ve C# ile geliştirildi.");
            File.WriteAllText(Path.Combine(tempDir, "Player.cs"), "public class Player { public int Speed = 10; }");
            File.WriteAllText(Path.Combine(tempDir, ".env"), "SECRET_KEY=SHOULD_NEVER_BE_SENT");
            File.WriteAllText(Path.Combine(tempDir, "bin", "ignored.cs"), "SHOULD_IGNORE_BIN");

            var project = new Project
            {
                Id = 1,
                Name = "Teyze Run",
                LocalPath = tempDir
            };

            string prompt = OllamaAiService.BuildUserPrompt(project, new List<KnowledgeItem>(), "Oyuncu hızı kaçtır?");

            Assert.Contains("<YEREL_PROJE_DOSYALARI>", prompt);
            Assert.Contains("README.md", prompt);
            Assert.Contains("Oyun Unity ve C# ile geliştirildi.", prompt);
            Assert.Contains("public int Speed = 10;", prompt);
            Assert.DoesNotContain("SHOULD_NEVER_BE_SENT", prompt);
            Assert.DoesNotContain("SHOULD_IGNORE_BIN", prompt);

            List<KnowledgeItem> extracted = ProjectFileReader.ExtractKnowledgeItems(1, tempDir);
            Assert.Single(extracted);
            Assert.Equal("Kurulum", extracted[0].Category);
            Assert.Contains("Oyun Unity ve C# ile geliştirildi.", extracted[0].Content);

            (string desc, string tech) = ProjectFileReader.InspectProjectMetadata(tempDir);
            Assert.Contains("Unity", desc);
            Assert.Contains("C#", tech);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Fact]
    public async Task GeminiService_ParsesResponseAndHandlesHttpErrorsWithoutExposingKey()
    {
        const string fakeKey = "TEST-KEY-DO-NOT-LEAK";
        using var okClient = new HttpClient(new JsonStubHandler(
            HttpStatusCode.OK,
            "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Veritabanı SQLite üzerindedir.\"}]}}]}"));
        var okService = new GeminiAiService(fakeKey, "gemini-3.5-flash-lite", httpClient: okClient);

        string answer = await okService.AskAsync(
            new Project { Id = 1, Name = "Test" },
            new List<KnowledgeItem>(),
            "Veritabanı nedir?");

        Assert.Equal("Veritabanı SQLite üzerindedir.", answer);

        using var forbiddenClient = new HttpClient(new JsonStubHandler(HttpStatusCode.Forbidden, "{}"));
        var forbiddenService = new GeminiAiService(fakeKey, "gemini-3.5-flash-lite", httpClient: forbiddenClient);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            forbiddenService.AskAsync(new Project { Id = 1, Name = "Test" }, new List<KnowledgeItem>(), "Test?"));

        Assert.Contains("API anahtarı", ex.Message);
        Assert.DoesNotContain(fakeKey, ex.Message);
    }

    private sealed class JsonStubHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _statusCode;
        private readonly string _json;

        public JsonStubHandler(HttpStatusCode statusCode, string json)
        {
            _statusCode = statusCode;
            _json = json;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_json, System.Text.Encoding.UTF8, "application/json")
            });
        }
    }

    private sealed class SlowStubHandler : HttpMessageHandler
    {
        private readonly TimeSpan _delay;

        public SlowStubHandler(TimeSpan delay)
        {
            _delay = delay;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            await Task.Delay(_delay, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
