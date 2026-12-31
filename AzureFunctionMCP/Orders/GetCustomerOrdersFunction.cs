
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using Microsoft.Extensions.Logging;
using System.ComponentModel;
using System.Text.Json;

namespace AzureFunctionMCP.Orders;

public sealed class GetCustomerOrdersFunction
{
    private readonly OrderService _orderService;
    private readonly ILogger<GetCustomerOrdersFunction> _logger;

    public GetCustomerOrdersFunction(
        OrderService orderService,
        ILogger<GetCustomerOrdersFunction> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [Function(nameof(GetCustomerOrdersFunction))]
    public async Task<string> Run(
        [McpToolTrigger(
            "get_customer_orders",
            "Returns orders for a specific customer.")]
        ToolInvocationContext context,

        [McpToolProperty(
            "customerId",
            "Unique customer identifier.",
            isRequired: true)]
        string customerId)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return JsonSerializer.Serialize(new
            {
                error = "CustomerId is required."
            });
        }

        _logger.LogInformation(
            "Fetching orders for customer {CustomerId}",
            customerId);

        var orders = await _orderService.GetByCustomerIdAsync(
            customerId);

        return JsonSerializer.Serialize(orders);
    }
}
