
using Azure.Monitor.OpenTelemetry.Exporter;
using AzureFunctionMCP.Orders;
using AzureFunctionMCP.RefundApprovals;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using ShopEasy.Agent;
using ShopEasy.Agent.Configuration;

var builder = FunctionsApplication.CreateBuilder(args);


builder.ConfigureFunctionsWebApplication();
builder.Logging.AddConsole();
builder.Services.AddShopEasyAgent();
builder.Services.AddSingleton<RefundApprovalService>();
builder.Services.AddSingleton<OrderService>();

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

builder.Logging.SetMinimumLevel(LogLevel.Information);

builder.Services.AddOpenTelemetry()
    .UseFunctionsWorkerDefaults();

var host = builder.Build();

// Initialize Refund Approval Table Storage
using (var scope = host.Services.CreateScope())
{
    var refundApprovalService = scope.ServiceProvider
        .GetRequiredService<RefundApprovalService>();

    await refundApprovalService.InitializeAsync();
}

// Initialize Orders Table Storage
using (var scope = host.Services.CreateScope())
{
    var orderService = scope.ServiceProvider
        .GetRequiredService<OrderService>();

    await orderService.InitializeAsync();
}

host.Run();
