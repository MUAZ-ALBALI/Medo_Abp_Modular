
using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.AIManagement.Workspaces;

namespace Medo;

public class WorkspaceDataSeederContributor
    : IDataSeedContributor, ITransientDependency
{
    private readonly IWorkspaceRepository _workspaceRepository;
    private readonly ApplicationWorkspaceManager _workspaceManager;

    public WorkspaceDataSeederContributor(IWorkspaceRepository workspaceRepository, ApplicationWorkspaceManager workspaceManager)
    {
        _workspaceRepository = workspaceRepository;
        _workspaceManager = workspaceManager;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        if (await _workspaceRepository.GetCountAsync() > 0)
        {
            return;
        }

        var ollamaAssistantWorkspace = await _workspaceManager.CreateAsync(
            name: "OllamaAssistant",
            provider: "Ollama",
            modelName: "llama3.2");
        ollamaAssistantWorkspace.ApiBaseUrl = "http://localhost:11434";
        ollamaAssistantWorkspace.ApiKey = "";
        ollamaAssistantWorkspace.EmbedderProvider = "Ollama";
        ollamaAssistantWorkspace.EmbedderModelName = "nomic-embed-text";
        ollamaAssistantWorkspace.EmbedderApiBaseUrl = "http://localhost:11434";
        ollamaAssistantWorkspace.EmbedderApiKey = "";
        ollamaAssistantWorkspace.VectorStoreProvider = "Pgvector";
        ollamaAssistantWorkspace.VectorStoreSettings = "Host=localhost;Port=5433;Database=ai_management;Username=postgres;Password=postgres";
        ollamaAssistantWorkspace.ApplicationName = "Medo.Web";

        await _workspaceRepository.InsertAsync(ollamaAssistantWorkspace);
        
        var openAiAssistantWorkspace = await _workspaceManager.CreateAsync(
            name: "OpenAIAssistant",
            provider: "OpenAI",
            modelName: "gpt-5.4");
        openAiAssistantWorkspace.ApiBaseUrl = "https://api.openai.com/v1";
        openAiAssistantWorkspace.ApiKey = "";
        openAiAssistantWorkspace.EmbedderProvider = "OpenAI";
        openAiAssistantWorkspace.EmbedderModelName = "text-embedding-3-small";
        openAiAssistantWorkspace.EmbedderApiBaseUrl = "https://api.openai.com/v1";
        openAiAssistantWorkspace.EmbedderApiKey = "";
        openAiAssistantWorkspace.VectorStoreProvider = "Pgvector";
        openAiAssistantWorkspace.VectorStoreSettings = "Host=localhost;Port=5433;Database=ai_management;Username=postgres;Password=postgres";
        openAiAssistantWorkspace.ApplicationName = "Medo.Web";

        await _workspaceRepository.InsertAsync(openAiAssistantWorkspace);
    }
}
