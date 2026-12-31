
using AzureFunctionMCP.RefundApprovals;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Extensions.Mcp;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace AzureFunctionMCP.RefundApprovals;

public class RefundApprovalFunctions
{
    private readonly RefundApprovalService _service;
    private readonly ILogger<RefundApprovalFunctions> _logger;

    public RefundApprovalFunctions(RefundApprovalService service, ILogger<RefundApprovalFunctions> logger)
    {
        _service = service;
        _logger = logger;
    }

    [Function(nameof(RequestRefundApproval))]
    public async Task<string> RequestRefundApproval(
    [McpToolTrigger("request_refund_approval","Creates a pending refund approval request. Does not execute a refund.")]
    CreateRefundApprovalRequest request, ToolInvocationContext context)
    {
        try
        {
            var entity = await _service.CreateAsync(request);
            _logger.LogInformation("Refund approval request created: {RequestId}", entity.RowKey);
            return JsonSerializer.Serialize(RefundApprovalService.ToResponse(entity));
        }
        catch (ArgumentException ex)
        {
            return JsonSerializer.Serialize(new
            {
                Success = false,
                Error = ex.Message
            });
        }
    }

    [Function(nameof(GetPendingRefundApprovals))]
    public async Task<string> GetPendingRefundApprovals(
    [McpToolTrigger(
        "get_pending_refund_approvals",
        "Gets all pending refund approval requests.")]
    ToolInvocationContext context)
    {
        try
        {   
            var requests = await _service.GetPendingAsync();
            return JsonSerializer.Serialize(requests.Select(RefundApprovalService.ToResponse));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve pending refund approvals");
            return JsonSerializer.Serialize(new
            {
                Success = false,
                Error = "Unable to retrieve pending refund approvals."
            });
        }
    }

    [Function(nameof(GetRefundApproval))]
    public async Task<string> GetRefundApproval(
    [McpToolTrigger("get_refund_approval","Gets a refund approval request by its request ID.")]
    string requestId,
    ToolInvocationContext context)
    {
        try
        {
            var entity = await _service.GetAsync(requestId);

            if (entity is null)
            {
                return JsonSerializer.Serialize(new
                {
                    Success = false,
                    Error = "Refund approval request not found."
                });
            }

            return JsonSerializer.Serialize(
                RefundApprovalService.ToResponse(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve refund approval {RequestId}", requestId);

            return JsonSerializer.Serialize(new
            {
                Success = false,
                Error = "Unable to retrieve refund approval request."
            });
        }
    }
}
