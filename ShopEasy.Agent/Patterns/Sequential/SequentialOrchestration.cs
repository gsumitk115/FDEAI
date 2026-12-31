using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using ShopEasy.Agent.Agent;

namespace ShopEasy.Agent.Patterns.Sequential;

public static class SequentialOrchestration
{
    public static Workflow Build(IChatClient chatClient, IList<AITool> tools, string aiProvider)
    {
        // 1. Create Specialist Agents
        AIAgent orderAgent = AgentFactory.CreateOrderAgent(chatClient, tools, aiProvider);
        AIAgent refundAgent = AgentFactory.CreateRefundAgent(chatClient, tools, aiProvider);
        AIAgent customerAgent = AgentFactory.CreateCustomerAgent(chatClient, tools, aiProvider);

        // 2. Build Sequential Workflow
        return AgentWorkflowBuilder.CreateSequentialBuilderWith(
                [orderAgent, refundAgent, customerAgent]).WithChainOnlyAgentResponses(false)
                .Build();
    }
}