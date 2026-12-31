
using Azure;
using Azure.Data.Tables;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace AzureFunctionMCP.RefundApprovals;

public sealed class RefundApprovalService
{
    private const string PartitionKey = "REFUND";

    private readonly TableClient _table;

    public RefundApprovalService(IConfiguration configuration)
    {
        var connectionString =
            configuration["RefundApprovals:StorageConnectionString"]
            ?? configuration["AzureWebJobsStorage"];

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Azure Storage connection string is missing.");
        }

        var tableName =
            configuration["RefundApprovals:TableName"]
            ?? "RefundApprovals";

        _table = new TableClient(connectionString, tableName);
    }

    public async Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        await _table.CreateIfNotExistsAsync(cancellationToken);
    }

    public async Task<RefundApprovalEntity> CreateAsync(
        CreateRefundApprovalRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.OrderId) ||
            string.IsNullOrWhiteSpace(request.CustomerId) ||
            string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new ArgumentException(
                "OrderId, CustomerId and Reason are required.");
        }

        if (!decimal.TryParse(
                request.Amount,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var amount) || amount <= 0)
        {
            throw new ArgumentException(
                "Amount must be a positive numeric value.");
        }

        var entity = new RefundApprovalEntity
        {
            PartitionKey = PartitionKey,
            RowKey = Guid.NewGuid().ToString("N"),
            OrderId = request.OrderId.Trim(),
            CustomerId = request.CustomerId.Trim(),
            Amount = amount.ToString(CultureInfo.InvariantCulture),
            Currency = string.IsNullOrWhiteSpace(request.Currency)
                ? "INR"
                : request.Currency.Trim().ToUpperInvariant(),
            Reason = request.Reason.Trim(),
            Status = "Pending",
            RequestedAtUtc = DateTimeOffset.UtcNow
        };

        await _table.AddEntityAsync(entity, cancellationToken);

        return entity;
    }

    public async Task<RefundApprovalEntity?> GetAsync(
        string requestId,
        CancellationToken cancellationToken = default)
    {
        var result =
            await _table.GetEntityIfExistsAsync<RefundApprovalEntity>(
                PartitionKey,
                requestId,
                cancellationToken: cancellationToken);

        return result.HasValue ? result.Value : null;
    }

    public async Task<IReadOnlyList<RefundApprovalEntity>>
        GetPendingAsync(
            CancellationToken cancellationToken = default)
    {
        var results = new List<RefundApprovalEntity>();

        await foreach (var entity in _table.QueryAsync<RefundApprovalEntity>(
            x => x.PartitionKey == PartitionKey &&
                 x.Status == "Pending",
            cancellationToken: cancellationToken))
        {
            results.Add(entity);
        }

        return results;
    }

    public async Task<RefundApprovalEntity> DecideAsync(
        string requestId,
        RefundDecisionRequest decision,
        CancellationToken cancellationToken = default)
    {
        if (!string.Equals(
                decision.Decision,
                "approve",
                StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(
                decision.Decision,
                "reject",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Decision must be approve or reject.");
        }

        if (string.IsNullOrWhiteSpace(decision.ApproverId))
        {
            throw new ArgumentException(
                "ApproverId is required.");
        }

        var entity = await GetAsync(requestId, cancellationToken);

        if (entity is null)
        {
            throw new KeyNotFoundException(
                $"Approval request {requestId} was not found.");
        }

        if (entity.Status != "Pending")
        {
            throw new InvalidOperationException(
                $"Request already decided: {entity.Status}");
        }

        entity.Status =
            decision.Decision.Equals(
                "approve",
                StringComparison.OrdinalIgnoreCase)
                ? "Approved"
                : "Rejected";

        entity.DecidedAtUtc = DateTimeOffset.UtcNow;
        entity.DecidedBy = decision.ApproverId.Trim();
        entity.DecisionComment = decision.Comment?.Trim();

        try
        {
            await _table.UpdateEntityAsync(
                entity,
                entity.ETag,
                TableUpdateMode.Replace,
                cancellationToken);

            return entity;
        }
        catch (RequestFailedException ex)
            when (ex.Status == 412 || ex.Status == 409)
        {
            throw new InvalidOperationException(
                "Request was already updated by another approver.",
                ex);
        }
    }

    public static RefundApprovalResponse ToResponse(
        RefundApprovalEntity entity)
    {
        return new RefundApprovalResponse(
            entity.RowKey,
            entity.OrderId,
            entity.CustomerId,
            entity.Amount,
            entity.Currency,
            entity.Reason,
            entity.Status,
            entity.RequestedAtUtc,
            entity.DecidedAtUtc,
            entity.DecidedBy,
            entity.DecisionComment);
    }
}
