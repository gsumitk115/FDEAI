
using Azure;
using Azure.Data.Tables;

namespace AzureFunctionMCP.Orders;

public sealed class OrderEntity : ITableEntity
{
    public string PartitionKey { get; set; } = string.Empty;
    public string RowKey { get; set; } = string.Empty;

    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }

    public string CustomerId { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;

    public string Amount { get; set; } = "0";
    public string Currency { get; set; } = "INR";

    public DateTimeOffset OrderDateUtc { get; set; }
    public string ProductName { get; set; } = string.Empty;
}
