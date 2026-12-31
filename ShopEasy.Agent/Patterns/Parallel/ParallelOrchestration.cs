
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using ShopEasy.Agent.Agent;

namespace ShopEasy.Agent.Patterns.Parallel;

public static class ParallelOrchestration
{
    public static Workflow Build(IChatClient chatClient, IList<AITool> tools, string aiProvider)
    {
        // 1. Assign only relevant tools to each specialist

        var orderTools = SelectTools(tools, "get_customer_orders");
        var refundTools = SelectTools(tools, "get_pending_refund_approvals", "get_refund_approval", "request_refund_approval");
        var customerTools = SelectTools(tools, "get_customers");

        // 2. Create Specialist Agents

        AIAgent orderAgent = AgentFactory.CreateOrderAgent(chatClient, orderTools, aiProvider);
        AIAgent refundAgent = AgentFactory.CreateRefundAgent(chatClient, refundTools, aiProvider);
        AIAgent customerAgent = AgentFactory.CreateCustomerAgent(chatClient, customerTools, aiProvider);

        // 3. Build Concurrent Workflow
        var parallelWorkflow = AgentWorkflowBuilder.CreateConcurrentBuilderWith([orderAgent, refundAgent, customerAgent])
            .WithAggregator(agentResults =>
            {
                var combinedResponses = new List<string>();
                foreach (var agentMessages in agentResults)
                {
                    var response = agentMessages.LastOrDefault(m => m.Role == ChatRole.Assistant)?.Text;
                    if (!string.IsNullOrWhiteSpace(response))
                    {
                        combinedResponses.Add(response);
                    }
                }
                return
                [
                    new ChatMessage(ChatRole.Assistant,string.Join("\n\n", combinedResponses))
                ];
            })
            .Build();

        // 4. Wrap Parallel Workflow as an Agent

        AIAgent parallelAgent = parallelWorkflow.AsAIAgent(
            id: "parallel_specialists",
            name: "Parallel Specialists",
            description: "Runs Order, Refund and Customer agents concurrently.",
            includeWorkflowOutputsInResponse: true);

        // 5. Create Synthesis Agent with tool-call filtering

        AIAgent synthesisAgent = new ToolCallFilteringAgent(AgentFactory.CreateSynthesisAgent(chatClient, aiProvider));

        // 6. Execute Parallel first, then Synthesis

        return AgentWorkflowBuilder.BuildSequential([parallelAgent, synthesisAgent]);
    }

    // Helper method for tool selection

    private static IList<AITool> SelectTools(IList<AITool> allTools, params string[] toolNames)
    {
        return allTools.Where(tool => toolNames.Contains(tool.Name, StringComparer.OrdinalIgnoreCase)).ToList();
    }
}
