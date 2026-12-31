
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

using ShopEasy.Agent.Agent;

namespace ShopEasy.Agent.Patterns.GroupChat;

public static class GroupChatOrchestration
{
    public static Workflow Build(IChatClient chatClient, IList<AITool> tools, string aiProvider)
    {
        // 1. Assign relevant tools to each specialist

        var orderTools = tools.Where(t => t.Name.Equals("get_customer_orders", StringComparison.OrdinalIgnoreCase)).ToList();

        var refundTools = tools.Where(t => new[]
            {
                "get_pending_refund_approvals",
                "get_refund_approval",
                "request_refund_approval"
            }.Contains(t.Name, StringComparer.OrdinalIgnoreCase)).ToList();

        var customerTools = tools
            .Where(t => t.Name.Equals(
                "get_customers",
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        // 2. Create specialist agents

        AIAgent orderAgent = AgentFactory.CreateOrderAgent(chatClient, orderTools, aiProvider);
        AIAgent refundAgent = AgentFactory.CreateRefundAgent(chatClient, refundTools, aiProvider);
        AIAgent customerAgent = AgentFactory.CreateCustomerAgent(chatClient, customerTools, aiProvider);

        // 3. Create Group Chat workflow

        return AgentWorkflowBuilder
            .CreateGroupChatBuilderWith(agents =>
                new RoundRobinGroupChatManager(agents)
                {
                    MaximumIterationCount = 5
                })
            .AddParticipants(
                orderAgent,
                refundAgent,
                customerAgent)
            .Build();
    }
}
