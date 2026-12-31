
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace AzureFunctionMCP.Orders;

public sealed class OrderQueryFunction
{
    private readonly OrderService _orderService;
    private readonly ILogger<OrderQueryFunction> _logger;

    public OrderQueryFunction(
        OrderService orderService,
        ILogger<OrderQueryFunction> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [Function("GetCustomerOrders")]
    public async Task<IActionResult> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "get",
            Route = "customers/{customerId}/orders")]
        HttpRequest request,
        string customerId,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return new BadRequestObjectResult(new
            {
                error = "CustomerId is required."
            });
        }

        var orders = await _orderService.GetByCustomerIdAsync(
            customerId,
            cancellationToken);

        _logger.LogInformation(
            "Retrieved {Count} orders for customer {CustomerId}",
            orders.Count,
            customerId);

        return new OkObjectResult(orders);
    }
}
