using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI.Chat;

namespace CampusAI.LlmProviders;

public static class DependencyInjection
{
    public static IServiceCollection AddLlmProviders(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IChatClient>(_ => CreateChatClient(configuration));
        return services;
    }

    private static IChatClient CreateChatClient(IConfiguration configuration)
    {
        var provider = configuration["Llm:Provider"];
        if (string.IsNullOrWhiteSpace(provider))
        {
            throw new InvalidOperationException(
                "LLM provider is not configured. Set Llm:Provider to AzureFoundry, OpenAI, OpenAICompatible, or Ollama.");
        }

        return provider.Trim().ToLowerInvariant() switch
        {
            "azurefoundry" or "azureopenai" => CreateAzureFoundryClient(configuration),
            "openai" => CreateOpenAiClient(configuration),
            "openaicompatible" => CreateOpenAiCompatibleClient(configuration),
            "ollama" => CreateOllamaClient(configuration),
            _ => throw new InvalidOperationException(
                $"Unsupported LLM provider '{provider}'. Supported providers are AzureFoundry, OpenAI, OpenAICompatible, and Ollama.")
        };
    }

    private static IChatClient CreateAzureFoundryClient(IConfiguration configuration)
    {
        var endpoint = GetRequiredSetting(configuration, "Foundry:Endpoint");
        var deployment = GetRequiredSetting(configuration, "Foundry:ChatDeployment");

        return new AzureOpenAIClient(
                new Uri(endpoint),
                new DefaultAzureCredential())
            .GetChatClient(deployment)
            .AsIChatClient();
    }

    private static IChatClient CreateOpenAiClient(IConfiguration configuration)
    {
        var apiKey = GetRequiredSetting(configuration, "OpenAI:ApiKey");
        var model = GetRequiredSetting(configuration, "OpenAI:Model");

        return new ChatClient(model, apiKey).AsIChatClient();
    }

    private static IChatClient CreateOpenAiCompatibleClient(IConfiguration configuration)
    {
        var endpoint = GetRequiredSetting(configuration, "OpenAICompatible:Endpoint");
        var apiKey = GetRequiredSetting(configuration, "OpenAICompatible:ApiKey");
        var model = GetRequiredSetting(configuration, "OpenAICompatible:Model");
        var options = new OpenAI.OpenAIClientOptions
        {
            Endpoint = new Uri(endpoint)
        };

        return new ChatClient(
                model,
                new System.ClientModel.ApiKeyCredential(apiKey),
                options)
            .AsIChatClient();
    }

    private static IChatClient CreateOllamaClient(IConfiguration configuration)
    {
        var endpoint = GetRequiredSetting(configuration, "Ollama:Endpoint");
        var model = GetRequiredSetting(configuration, "Ollama:Model");

        // Use OpenAI-compatible endpoint for Ollama (more stable than native API)
        // Format: http://localhost:11434/v1
        if (!endpoint.EndsWith("/v1"))
        {
            endpoint = endpoint.TrimEnd('/') + "/v1";
        }

        var options = new OpenAI.OpenAIClientOptions
        {
            Endpoint = new Uri(endpoint)
        };

        return new ChatClient(
                model,
                new System.ClientModel.ApiKeyCredential("ollama"), // Ollama doesn't require a real API key
                options)
            .AsIChatClient();
    }

    private static string GetRequiredSetting(
        IConfiguration configuration,
        string key)
    {
        var value = configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Required LLM provider setting '{key}' is missing or empty.");
        }

        return value;
    }
}
