
using AzureFunctionMCP.RefundApprovals;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace AzureFunctionMCP.RefundApprovals;

public class RefundApprovalHttpFunctions
{
    private readonly RefundApprovalService _service;
    private readonly ILogger<RefundApprovalHttpFunctions> _logger;

    public RefundApprovalHttpFunctions(
        RefundApprovalService service,
        ILogger<RefundApprovalHttpFunctions> logger)
    {
        _service = service;
        _logger = logger;
    }

    [Function(nameof(GetPendingRefundApprovalsHttp))]
    public async Task<HttpResponseData> GetPendingRefundApprovalsHttp(
        [HttpTrigger(AuthorizationLevel.Function, "get",Route = "refund-approvals/pending")]
        HttpRequestData req)
    {
        try
        {
            var requests = await _service.GetPendingAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync(JsonSerializer.Serialize(requests.Select(RefundApprovalService.ToResponse)));
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve pending refunds.");
            var response = req.CreateResponse(HttpStatusCode.InternalServerError);
            await response.WriteStringAsync("""{"error":"Unable to retrieve pending refunds."}""");
            return response;
        }
    }

    [Function(nameof(GetRefundApprovalHttp))]
    public async Task<HttpResponseData> GetRefundApprovalHttp([HttpTrigger(AuthorizationLevel.Function, "get",
        Route = "refund-approvals/{requestId}")] HttpRequestData req, string requestId)
    {
        var entity = await _service.GetAsync(requestId);
        if (entity is null)
        {
            var notFound = req.CreateResponse(HttpStatusCode.NotFound);
            return notFound;
        }
        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteStringAsync(JsonSerializer.Serialize(RefundApprovalService.ToResponse(entity)));
        return response;
    }


    [Function(nameof(DecideRefundApprovalHttp))]
    public async Task<HttpResponseData> DecideRefundApprovalHttp([HttpTrigger(AuthorizationLevel.Function, "post",
        Route = "refund-approvals/{requestId}/decision")]HttpRequestData req, string requestId)
    {
        try
        {
            var decision = await req.ReadFromJsonAsync<RefundDecisionRequest>();
            if (decision is null)
            {
                var badRequest = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequest.WriteStringAsync("Invalid decision request.");
                return badRequest;
            }

            var entity = await _service.DecideAsync(requestId, decision);
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync(JsonSerializer.Serialize(RefundApprovalService.ToResponse(entity)));
            return response;
        }
        catch (KeyNotFoundException)
        {
            return req.CreateResponse(HttpStatusCode.NotFound);
        }
        catch (ArgumentException ex)
        {
            var response = req.CreateResponse(HttpStatusCode.BadRequest);
            await response.WriteStringAsync(ex.Message);
            return response;
        }
        catch (InvalidOperationException ex)
        {
            var response = req.CreateResponse(HttpStatusCode.Conflict);
            await response.WriteStringAsync(ex.Message);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to decide refund approval {RequestId}", requestId);
            var response = req.CreateResponse(HttpStatusCode.InternalServerError);
            await response.WriteStringAsync("Unable to process refund decision.");
            return response;
        }
    }

}
