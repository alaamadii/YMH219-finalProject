using ProjectBrainLite.Models;

namespace ProjectBrainLite.Services;

/// <summary>
/// Defines local AI assistant operations scoped to a selected software project.
/// </summary>
public interface IAiService
{
    /// <summary>
    /// Gets the configured local Ollama HTTP base endpoint.
    /// </summary>
    string Endpoint { get; }

    /// <summary>
    /// Gets or sets the selected Ollama model name used for question answering.
    /// </summary>
    string SelectedModel { get; set; }

    /// <summary>
    /// Retrieves the list of installed local Ollama models from the configured endpoint.
    /// </summary>
    /// <param name="cancellationToken">Token used to cancel the HTTP request.</param>
    /// <returns>A list of installed model names.</returns>
    Task<List<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends the selected project, its knowledge entries, and the developer's question to the AI service.
    /// </summary>
    /// <param name="project">The currently selected project.</param>
    /// <param name="knowledgeItems">Knowledge items belonging only to <paramref name="project"/>.</param>
    /// <param name="question">The developer's question.</param>
    /// <param name="cancellationToken">Token used to cancel the HTTP request.</param>
    /// <returns>The Turkish AI answer grounded strictly in the provided project data.</returns>
    Task<string> AskAsync(
        Project project,
        List<KnowledgeItem> knowledgeItems,
        string question,
        CancellationToken cancellationToken = default);
}
