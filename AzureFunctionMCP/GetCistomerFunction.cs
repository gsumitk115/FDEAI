using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AzureFunctionMCP;

public class GetCistomerFunction
{
    private readonly ILogger<GetCistomerFunction> _logger;

    public GetCistomerFunction(ILogger<GetCistomerFunction> logger)
    {
        _logger = logger;
    }

    [Function(nameof(GetCistomerFunction))]
    public string Run(
        [McpToolTrigger("get_customers", "Returns a list of customers.")]
        ToolInvocationContext context)
    {
        _logger.LogInformation("Fetching hardcoded customers.");

        var customers = new[]
        {
            new
            {
                Id = 1,
                Name = "Rahul Sharma",
                Email = "rahul@example.com",
                City = "Delhi"
            },
            new
            {
                Id = 2,
                Name = "Priya Verma",
                Email = "priya@example.com",
                City = "Mumbai"
            },
            new
            {
                Id = 3,
                Name = "Amit Kumar",
                Email = "amit@example.com",
                City = "Bengaluru"
            }
        };

        return JsonSerializer.Serialize(customers);
    }
}