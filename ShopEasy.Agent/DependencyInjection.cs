
using Azure.Search.Documents;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using ShopEasy.Agent.Configuration;
using ShopEasy.Agent.Services;
using System.ClientModel;
using ModelContextProtocol.Client;

namespace ShopEasy.Agent;

public static class DependencyInjection
{
    public static IServiceCollection AddShopEasyAgent(
        this IServiceCollection services)
    {
        services.AddSingleton<EmbeddingService>(sp =>
        {
            var options = sp.GetRequiredService<
                IOptions<ShopEasyAgentOptions>>().Value;

            return new EmbeddingService(
                options.OpenAI.ApiKey,
                options.OpenAI.EmbeddingModel);
        });

        services.AddSingleton<RetrievalService>(sp =>
        {
            var options = sp.GetRequiredService<
                IOptions<ShopEasyAgentOptions>>().Value;

            var searchOptions = new AzureSearchOptions
            {
                Endpoint = options.AzureSearch.Endpoint,
                ApiKey = options.AzureSearch.ApiKey,
                IndexName = options.AzureSearch.IndexName
            };

            return new RetrievalService(
                searchOptions,
                sp.GetRequiredService<EmbeddingService>());
        });

        services.AddSingleton<ContextBuilder>();

        services.AddSingleton<IChatClient>(sp =>
        {
            var options = sp.GetRequiredService<
                IOptions<ShopEasyAgentOptions>>().Value;

            return options.AIProvider.Trim().ToLowerInvariant() switch
            {
                "groq" => new ChatClient(
                    options.Groq.Model,
                    new ApiKeyCredential(options.Groq.ApiKey),
                    new OpenAIClientOptions
                    {
                        Endpoint = new Uri(options.Groq.Endpoint)
                    })
                    .AsIChatClient(),

                "openai" => new ChatClient(
                    options.OpenAI.ChatModel,
                    new ApiKeyCredential(options.OpenAI.ApiKey))
                    .AsIChatClient(),

                _ => throw new InvalidOperationException(
                    $"Unsupported AI provider: {options.AIProvider}")
            };
        });

        return services;
    }
}
