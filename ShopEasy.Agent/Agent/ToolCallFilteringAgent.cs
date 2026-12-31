
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ShopEasy.Agent.Agent;

public sealed class ToolCallFilteringAgent(AIAgent innerAgent)
    : DelegatingAIAgent(innerAgent)
{
    protected override Task<AgentResponse> RunCoreAsync(
        IEnumerable<ChatMessage> messages,
        AgentSession? session = null,
        AgentRunOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        return base.RunCoreAsync(
            WithoutToolCallMessages(messages),
            session,
            options,
            cancellationToken);
    }

    protected override IAsyncEnumerable<AgentResponseUpdate>
        RunCoreStreamingAsync(
            IEnumerable<ChatMessage> messages,
            AgentSession? session = null,
            AgentRunOptions? options = null,
            CancellationToken cancellationToken = default)
    {
        return base.RunCoreStreamingAsync(
            WithoutToolCallMessages(messages),
            session,
            options,
            cancellationToken);
    }

    private static List<ChatMessage> WithoutToolCallMessages(
        IEnumerable<ChatMessage> messages)
    {
        return messages
            .Where(m => !m.Contents.Any(c =>
                c is FunctionCallContent or FunctionResultContent))
            .ToList();
    }
}
