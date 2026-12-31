
using Azure;
using Azure.Data.Tables;
using System.ComponentModel;

namespace AzureFunctionMCP.RefundApprovals;

public sealed class RefundApprovalEntity : ITableEntity
{
    public string PartitionKey { get; set; } = "REFUND";
    public string RowKey { get; set; } = string.Empty;

    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }

    public string OrderId { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;

    // Store monetary value as invariant string.
    public string Amount { get; set; } = string.Empty;
    public string Currency { get; set; } = "INR";

    public string Reason { get; set; } = string.Empty;

    // Pending, Approved, Rejected
    public string Status { get; set; } = "Pending";

    public DateTimeOffset RequestedAtUtc { get; set; }
    public DateTimeOffset? DecidedAtUtc { get; set; }

    public string? DecidedBy { get; set; }
    public string? DecisionComment { get; set; }
}

public sealed class CreateRefundApprovalRequest
{
    [Description("Unique order identifier.")]
    public required string OrderId { get; init; }

    [Description("Customer identifier.")]
    public required string CustomerId { get; init; }

    [Description("Positive refund amount.")]
    public required string Amount { get; init; }

    [Description("Currency code, defaults to INR.")]
    public string Currency { get; init; } = "INR";

    [Description("Reason for requesting the refund.")]
    public required string Reason { get; init; }
}

public sealed record RefundDecisionRequest(
    string Decision,
    string ApproverId,
    string? Comment);

public sealed record RefundApprovalResponse(
    string RequestId,
    string OrderId,
    string CustomerId,
    string Amount,
    string Currency,
    string Reason,
    string Status,
    DateTimeOffset RequestedAtUtc,
    DateTimeOffset? DecidedAtUtc,
    string? DecidedBy,
    string? DecisionComment);
