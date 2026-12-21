using System.ComponentModel.DataAnnotations;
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
