
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using ShopEasy.Agent.Agent;

namespace ShopEasy.Agent.Patterns.Supervisor;

public static class SupervisorOrchestration
{
    public static Workflow Build(IChatClient chatClient, IList<AITool> tools, string aiProvider)
    {
        // 1. Supervisor Agent
        AIAgent supervisorAgent = AgentFactory.CreateSupervisorAgent(chatClient, aiProvider);

        // 2. Order Specialist
        AIAgent orderAgent = AgentFactory.CreateOrderAgent(chatClient, tools, aiProvider);

        // 3. Refund Specialist
        AIAgent refundAgent = AgentFactory.CreateRefundAgent(chatClient, tools, aiProvider);

        // 4. Customer Specialist
        AIAgent customerAgent = AgentFactory.CreateCustomerAgent(chatClient, tools, aiProvider);

        // 5. Build Supervisor Workflow
        return AgentWorkflowBuilder.CreateMagenticBuilderWith(supervisorAgent).AddParticipants([orderAgent,refundAgent,customerAgent])
            .WithMaxRounds(5)
            .WithMaxResets(3)
            .WithMaxStalls(2)
            .RequirePlanSignoff(false)
            .Build();
    }
}
