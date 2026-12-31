
using Azure.Data.Tables;
using Microsoft.Extensions.Configuration;

namespace AzureFunctionMCP.Orders;

public sealed class OrderService
{
    private const string TableName = "Orders";

    private readonly TableClient _table;

    public OrderService(IConfiguration configuration)
    {
        var connectionString =
            configuration["AzureWebJobsStorage"];

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Azure Storage connection string is missing.");
        }

        _table = new TableClient(connectionString, TableName);
    }

    public async Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        await _table.CreateIfNotExistsAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OrderEntity>> GetByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            throw new ArgumentException(
                "CustomerId is required.");
        }

        var orders = new List<OrderEntity>();

        await foreach (var order in _table.QueryAsync<OrderEntity>(
            x => x.PartitionKey == customerId.Trim(),
            cancellationToken: cancellationToken))
        {
            orders.Add(order);
        }

        return orders;
    }

    public async Task CreateAsync(
        OrderEntity order,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(order.CustomerId) ||
            string.IsNullOrWhiteSpace(order.RowKey))
        {
            throw new ArgumentException(
                "CustomerId and OrderId are required.");
        }

        order.PartitionKey = order.CustomerId.Trim();

        await _table.AddEntityAsync(order, cancellationToken);
    }
}
