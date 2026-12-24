
using Azure.Monitor.OpenTelemetry.Exporter;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using ShopEasy.Agent.Configuration;
using ShopEasy.Agent;

var builder = FunctionsApplication.CreateBuilder(args);


builder.ConfigureFunctionsWebApplication();
builder.Services.AddShopEasyAgent();


// ShopEasy Agent configuration
builder.Services.Configure<ShopEasyAgentOptions>(options =>
{
    options.AIProvider = builder.Configuration["AIProvider"] ?? "Groq";
    options.OpenAI.ChatModel = builder.Configuration["OpenAI:ChatModel"] ?? "";

    options.Groq.ApiKey = builder.Configuration["Groq:ApiKey"] ?? "";
    options.Groq.Endpoint = builder.Configuration["Groq:Endpoint"] ?? "";
    options.Groq.Model = builder.Configuration["Groq:Model"] ?? "";

    options.OpenAI.ApiKey = builder.Configuration["OpenAI:ApiKey"] ?? "";
    options.OpenAI.EmbeddingModel = builder.Configuration["OpenAI:EmbeddingModel"] ?? "";

    options.AzureSearch.Endpoint = builder.Configuration["AzureSearch:Endpoint"] ?? "";
    options.AzureSearch.ApiKey = builder.Configuration["AzureSearch:ApiKey"] ?? "";
    options.AzureSearch.IndexName = builder.Configuration["AzureSearch:IndexName"] ?? "";

    options.MCP.Endpoint = builder.Configuration["MCP:Endpoint"] ?? "";
    options.MCP.FunctionKey = builder.Configuration["MCP:FunctionKey"] ?? "";
});

builder.Services.AddOpenTelemetry()
    .UseFunctionsWorkerDefaults();

builder.Build().Run();
