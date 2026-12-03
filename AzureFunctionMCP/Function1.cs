using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using Microsoft.Extensions.Logging;

namespace AzureFunctionMCP;

public class AgentTool
{
    private readonly ILogger<AgentTool> _logger;

    public AgentTool(ILogger<AgentTool> logger)
    {
        _logger = logger;
    }

    [Function("AgentToolAddNumbers")]
    public int Run(
        [McpToolTrigger("add_numbers", "Adds two numbers and returns their sum.")]
        ToolInvocationContext context,
        [McpToolProperty("number1", "First number")]
        int number1,
        [McpToolProperty("number2", "Second number")]
        int number2)
    {
        _logger.LogInformation("Adding {Number1} and {Number2}", number1, number2);
        return number1 + number2;
    }
}