
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using ShopEasy.Agent.Agent;

namespace ShopEasy.Agent.Patterns.Router;

public static class RouterOrchestration
{

    public static Workflow Build(IChatClient chatClient, IList<AITool> tools, string aiProvider)
    {
        // 1. Triage Agent
        AIAgent triageAgent = AgentFactory.CreateTriageAgent(chatClient, aiProvider);

        // 2. Specialist Agents
        AIAgent orderAgent = AgentFactory.CreateOrderAgent(chatClient, tools, aiProvider);

        AIAgent refundAgent = AgentFactory.CreateRefundAgent(chatClient, tools, aiProvider);

        AIAgent productAgent = AgentFactory.CreateProductAgent(chatClient, tools, aiProvider);

        AIAgent customerAgent = AgentFactory.CreateCustomerAgent(chatClient, tools, aiProvider);

        // 3. Build Handoff Workflow
        return AgentWorkflowBuilder
            .CreateHandoffBuilderWith(triageAgent)
            .WithHandoffs(
                triageAgent,
                [orderAgent, refundAgent, productAgent, customerAgent])
            .WithAutonomousMode(
                agents: [triageAgent],
                turnLimit: 2,
                continuationPrompt:
                    "You are a router. Do not answer the customer. " +
                    "Select the appropriate specialist and invoke its handoff tool.")
            .Build();
    }

}
