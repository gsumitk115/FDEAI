
using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AzureFunctionMCP.Orders;

public sealed class OrderSeedFunction
{
    private readonly OrderService _orderService;
    private readonly ILogger<OrderSeedFunction> _logger;

    public OrderSeedFunction(
        OrderService orderService,
        ILogger<OrderSeedFunction> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [Function("CreateOrder")]
    public async Task<IActionResult> Run(
        [HttpTrigger(
            AuthorizationLevel.Function,
            "post",
            Route = "orders")] HttpRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await request.ReadFromJsonAsync<OrderEntity>(
                cancellationToken: cancellationToken);

            if (order is null ||
                string.IsNullOrWhiteSpace(order.CustomerId) ||
                string.IsNullOrWhiteSpace(order.RowKey) ||
                string.IsNullOrWhiteSpace(order.OrderStatus))
            {
                return new BadRequestObjectResult(new
                {
                    error = "CustomerId, OrderId and OrderStatus are required."
                });
            }

            await _orderService.InitializeAsync(cancellationToken);

            order.CustomerId = order.CustomerId.Trim();
            order.RowKey = order.RowKey.Trim();

            await _orderService.CreateAsync(order, cancellationToken);

            _logger.LogInformation(
                "Order {OrderId} created for customer {CustomerId}",
                order.RowKey,
                order.CustomerId);

            return new CreatedResult(
                $"/api/orders/{order.RowKey}",
                new
                {
                    message = "Order created successfully.",
                    orderId = order.RowKey,
                    customerId = order.CustomerId
                });
        }
        catch (RequestFailedException ex) when (ex.Status == 409)
        {
            return new ConflictObjectResult(new
            {
                error = "Order already exists."
            });
        }
        catch (JsonException)
        {
            return new BadRequestObjectResult(new
            {
                error = "Invalid JSON request body."
            });
        }
    }
}
