namespace ShopEasy.Agent.Configuration;

public sealed class ShopEasyAgentOptions
{
    public string AIProvider { get; set; } = "Groq";
    public GroqOptions Groq { get; set; } = new();
    public OpenAIOptions OpenAI { get; set; } = new();
    public AzureSearchOptions AzureSearch { get; set; } = new();
    public McpOptions MCP { get; set; } = new();
}

public sealed class GroqOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
}

public sealed class OpenAIOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string EmbeddingModel { get; set; } = string.Empty;
    public string ChatModel { get; set; } = string.Empty;
}

public sealed class AzureSearchOptions
{
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string IndexName { get; set; } = string.Empty;
}

public sealed class McpOptions
{
    public string Endpoint { get; set; } = string.Empty;
    public string FunctionKey { get; set; } = string.Empty;
}


