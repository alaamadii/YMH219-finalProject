using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ProjectBrainLite.Models;

namespace ProjectBrainLite.Services;

/// <summary>
/// Implements <see cref="IAiService"/> using the Google Gemini REST API over <see cref="HttpClient"/>.
/// </summary>
public class GeminiAiService : IAiService
{
    /// <summary>
    /// Default Google Generative Language API base endpoint.
    /// </summary>
    public const string DefaultEndpoint = "https://generativelanguage.googleapis.com/v1beta";

    /// <summary>
    /// Default fast Gemini model identifier.
    /// </summary>
    public const string DefaultModel = "gemini-3.5-flash-lite";

    private const string ApiKeyEnvVar = "GEMINI_API_KEY";
    private const string ModelEnvVar = "PROJECTBRAIN_GEMINI_MODEL";

    private static readonly string[] PreferredModels =
    {
        "gemini-3.5-flash-lite",
        "gemini-3.5-flash",
        "gemini-flash-lite-latest",
        "gemini-flash-latest",
        "gemini-3.1-flash-lite",
        "gemini-pro-latest"
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    /// <inheritdoc />
    public string Endpoint { get; }

    /// <inheritdoc />
    public string SelectedModel { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GeminiAiService"/> class.
    /// </summary>
    /// <param name="apiKey">Gemini API key (must not be committed to source control).</param>
    /// <param name="selectedModel">Optional Gemini model name; defaults to <see cref="DefaultModel"/>.</param>
    /// <param name="endpoint">Optional base endpoint override.</param>
    /// <param name="httpClient">Optional <see cref="HttpClient"/> instance for dependency injection and testing.</param>
    /// <param name="timeout">Optional request timeout; defaults to 60 seconds.</param>
    public GeminiAiService(
        string apiKey,
        string? selectedModel = null,
        string? endpoint = null,
        HttpClient? httpClient = null,
        TimeSpan? timeout = null)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ArgumentException("Gemini API anahtarı boş bırakılamaz.", nameof(apiKey));
        }

        _apiKey = apiKey.Trim();
        Endpoint = string.IsNullOrWhiteSpace(endpoint)
            ? DefaultEndpoint
            : endpoint.Trim().TrimEnd('/');

        SelectedModel = !string.IsNullOrWhiteSpace(selectedModel)
            ? selectedModel.Trim()
            : (Environment.GetEnvironmentVariable(ModelEnvVar)?.Trim() ?? DefaultModel);

        _httpClient = httpClient ?? new HttpClient();
        if (httpClient is null)
        {
            _httpClient.Timeout = timeout ?? TimeSpan.FromSeconds(60);
        }
    }

    /// <summary>
    /// Attempts to load a Gemini API key from the environment or a local gitignored <c>.env</c> file.
    /// </summary>
    /// <returns>The configured API key if found; otherwise, <see langword="null"/>.</returns>
    public static string? TryLoadApiKey()
    {
        string? envValue = Environment.GetEnvironmentVariable(ApiKeyEnvVar);
        if (!string.IsNullOrWhiteSpace(envValue))
        {
            return envValue.Trim();
        }

        string localAppEnv = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ProjectBrainLite",
            ".env");

        string[] candidatePaths =
        {
            localAppEnv,
            Path.Combine(AppContext.BaseDirectory, ".env"),
            Path.Combine(Directory.GetCurrentDirectory(), ".env")
        };

        foreach (string path in candidatePaths)
        {
            string? value = ReadKeyFromEnvFile(path, ApiKeyEnvVar);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return null;
    }

    /// <summary>
    /// Creates <see cref="GeminiAiService"/> when a local API key is configured; otherwise returns <see cref="OllamaAiService"/>.
    /// </summary>
    /// <returns>An initialized <see cref="IAiService"/> implementation.</returns>
    public static IAiService CreateDefaultService()
    {
        string? apiKey = TryLoadApiKey();
        return !string.IsNullOrWhiteSpace(apiKey)
            ? new GeminiAiService(apiKey)
            : new OllamaAiService();
    }

    /// <inheritdoc />
    public async Task<List<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default)
    {
        string url = $"{Endpoint}/models";

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("x-goog-api-key", _apiKey);

            using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw BuildHttpStatusException(response.StatusCode, "Gemini model listesi alınamadı");
            }

            GeminiModelListResponse? payload = await response.Content.ReadFromJsonAsync<GeminiModelListResponse>(
                JsonOptions,
                cancellationToken);

            List<string> discovered = payload?.Models?
                .Where(m =>
                    !string.IsNullOrWhiteSpace(m.Name)
                    && m.SupportedGenerationMethods is not null
                    && m.SupportedGenerationMethods.Contains("generateContent", StringComparer.OrdinalIgnoreCase))
                .Select(m => m.Name!.Replace("models/", string.Empty, StringComparison.OrdinalIgnoreCase).Trim())
                .Where(IsSupportedChatModel)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            List<string> ordered = PreferredModels
                .Where(pref => discovered.Contains(pref, StringComparer.OrdinalIgnoreCase))
                .ToList();

            foreach (string model in discovered)
            {
                if (!ordered.Contains(model, StringComparer.OrdinalIgnoreCase))
                {
                    ordered.Add(model);
                }
            }

            if (ordered.Count == 0)
            {
                ordered.Add(DefaultModel);
            }

            if (string.IsNullOrWhiteSpace(SelectedModel)
                || !ordered.Contains(SelectedModel, StringComparer.OrdinalIgnoreCase))
            {
                SelectedModel = ordered[0];
            }

            return ordered;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TaskCanceledException ex)
        {
            throw new TimeoutException("Gemini servisine bağlanırken zaman aşımı oluştu.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException(
                "Gemini servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.",
                ex);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                "Gemini servisinden dönen model listesi çözümlenemedi.",
                ex);
        }
    }

    /// <inheritdoc />
    public async Task<string> AskAsync(
        Project project,
        List<KnowledgeItem> knowledgeItems,
        string question,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(knowledgeItems);

        string trimmedQuestion = question?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedQuestion))
        {
            throw new ValidationException("Lütfen bir soru yazın.");
        }

        string modelToUse = string.IsNullOrWhiteSpace(SelectedModel) ? DefaultModel : SelectedModel.Trim();

        List<KnowledgeItem> scopedKnowledge = knowledgeItems
            .Where(item => item.ProjectId == project.Id)
            .ToList();

        string systemPrompt = OllamaAiService.BuildSystemPrompt();
        string userPrompt = OllamaAiService.BuildUserPrompt(
            project,
            scopedKnowledge,
            trimmedQuestion,
            ProjectFileReader.DefaultLargeContextChars);

        var body = new GeminiGenerateRequest
        {
            SystemInstruction = new GeminiContent
            {
                Parts = new List<GeminiPart> { new() { Text = systemPrompt } }
            },
            Contents = new List<GeminiContent>
            {
                new()
                {
                    Role = "user",
                    Parts = new List<GeminiPart> { new() { Text = userPrompt } }
                }
            },
            GenerationConfig = new GeminiGenerationConfig
            {
                Temperature = 0.1
            }
        };

        string url = $"{Endpoint}/models/{Uri.EscapeDataString(modelToUse)}:generateContent";

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(body, options: JsonOptions)
            };
            request.Headers.Add("x-goog-api-key", _apiKey);

            using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw BuildHttpStatusException(response.StatusCode, $"Gemini yanıt üretemedi ({modelToUse})");
            }

            GeminiGenerateResponse? payload = await response.Content.ReadFromJsonAsync<GeminiGenerateResponse>(
                JsonOptions,
                cancellationToken);

            string? answer = payload?.Candidates?
                .FirstOrDefault()?.Content?.Parts?
                .Where(p => !string.IsNullOrWhiteSpace(p.Text))
                .Select(p => p.Text!.Trim())
                .Aggregate(string.Empty, (acc, next) => string.IsNullOrEmpty(acc) ? next : $"{acc}\n{next}")
                .Trim();

            if (string.IsNullOrWhiteSpace(answer))
            {
                throw new InvalidOperationException("Gemini servisi boş yanıt döndürdü.");
            }

            return answer;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TaskCanceledException ex)
        {
            throw new TimeoutException(
                "Gemini isteği zaman aşımına uğradı. Lütfen tekrar deneyin.",
                ex);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException(
                "Gemini servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.",
                ex);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                "Gemini yanıtı beklenmeyen bir biçimde döndü.",
                ex);
        }
    }

    private static bool IsSupportedChatModel(string modelName)
    {
        if (!modelName.StartsWith("gemini-", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        string[] excludedTokens =
        {
            "tts", "image", "transcribe", "embedding", "robotics",
            "computer-use", "deep-research", "nano-banana", "customtools",
            "gemini-2.5-flash", "gemini-2.0"
        };

        return !excludedTokens.Any(token => modelName.Contains(token, StringComparison.OrdinalIgnoreCase));
    }

    private static InvalidOperationException BuildHttpStatusException(HttpStatusCode statusCode, string prefix)
    {
        string detail = statusCode switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => "API anahtarı geçersiz veya yetkisiz.",
            HttpStatusCode.NotFound => "Seçilen Gemini modeli kullanılamıyor. Farklı bir model seçin.",
            HttpStatusCode.TooManyRequests => "İstek kotası aşıldı. Kısa bir süre sonra tekrar deneyin.",
            HttpStatusCode.ServiceUnavailable => "Seçilen Gemini modeli şu anda yoğun. Farklı bir model seçin veya biraz sonra tekrar deneyin.",
            _ => $"HTTP {(int)statusCode}."
        };

        return new InvalidOperationException($"{prefix}: {detail}");
    }

    private static string? ReadKeyFromEnvFile(string path, string keyName)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            foreach (string rawLine in File.ReadLines(path))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
                {
                    continue;
                }

                int eqIndex = line.IndexOf('=');
                if (eqIndex <= 0)
                {
                    continue;
                }

                string key = line[..eqIndex].Trim();
                if (!key.Equals(keyName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string value = line[(eqIndex + 1)..].Trim().Trim('"', '\'');
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }
        }
        catch (IOException)
        {
            return null;
        }

        return null;
    }

    private sealed class GeminiModelListResponse
    {
        [JsonPropertyName("models")]
        public List<GeminiModelItem>? Models { get; set; }
    }

    private sealed class GeminiModelItem
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("supportedGenerationMethods")]
        public List<string>? SupportedGenerationMethods { get; set; }
    }

    private sealed class GeminiGenerateRequest
    {
        [JsonPropertyName("systemInstruction")]
        public GeminiContent? SystemInstruction { get; set; }

        [JsonPropertyName("contents")]
        public List<GeminiContent> Contents { get; set; } = new();

        [JsonPropertyName("generationConfig")]
        public GeminiGenerationConfig? GenerationConfig { get; set; }
    }

    private sealed class GeminiGenerationConfig
    {
        [JsonPropertyName("temperature")]
        public double Temperature { get; set; }
    }

    private sealed class GeminiContent
    {
        [JsonPropertyName("role")]
        public string? Role { get; set; }

        [JsonPropertyName("parts")]
        public List<GeminiPart> Parts { get; set; } = new();
    }

    private sealed class GeminiPart
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    private sealed class GeminiGenerateResponse
    {
        [JsonPropertyName("candidates")]
        public List<GeminiCandidate>? Candidates { get; set; }
    }

    private sealed class GeminiCandidate
    {
        [JsonPropertyName("content")]
        public GeminiContent? Content { get; set; }
    }
}
