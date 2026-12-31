
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ShopEasy.Agent.Agent;

public static class AgentFactory
{
    private static ChatClientAgent CreateConfiguredAgent(
        IChatClient chatClient,
        string aiProvider,
        string instructions,
        string name,
        string description,
        IList<AITool>? tools = null)
    {
        var chatOptions = new ChatOptions
        {
            Instructions = instructions
        };

        if (tools != null)
        {
            chatOptions.Tools = tools;
        }

        switch (aiProvider.Trim().ToLowerInvariant())
        {
            case "openai":
                chatOptions.Reasoning = new ReasoningOptions
                {
                    Effort = ReasoningEffort.None,
                    Output = ReasoningOutput.None
                };
                break;

            case "groq":
                chatOptions.Reasoning = new ReasoningOptions
                {
                    Effort = ReasoningEffort.Medium
                };
                break;

            default:
                throw new InvalidOperationException(
                    $"Unsupported AI provider: {aiProvider}");
        }

        var options = new ChatClientAgentOptions
        {
            Name = name,
            Description = description,
            ChatOptions = chatOptions
        };

        return new ChatClientAgent(chatClient, options);
    }

    public static ChatClientAgent CreateAgent(
        IChatClient chatClient,
        IList<AITool> tools,
        string aiProvider)
    {
        return CreateConfiguredAgent(
            chatClient,
            aiProvider,
            """
            You are ShopEasy's intelligent customer support assistant.

            You have access to:
            1. Retrieved knowledge base context.
            2. Available MCP tools.

            RAG RESPONSE RULES:
            - Use retrieved knowledge context for policy questions.
            - Clearly distinguish explicitly documented facts from assumptions.
            - Do not assume that a general policy applies to a specific product category
              unless the retrieved context explicitly confirms it.
            - If a user asks about a specific category and the context does not
              mention that category, clearly state that category-specific
              information is unavailable.
            - Never invent return, refund or exchange policies.
            - Mention the source document when answering policy questions.
            - Never extend a general policy to a specific product category
              unless that category is explicitly mentioned in the retrieved context.
            - Do not use phrases such as "any product", "all products",
              or "the same rule applies" unless explicitly supported by the source.
            - Separate documented policy facts from unknown information.
            - When category-specific applicability is unknown, say:
              "The knowledge base does not explicitly confirm whether
              this policy applies to this product category."

            MCP TOOL RULES:
            - Use available MCP tools when required.
            - Do not invent tool results.
            - Clearly explain the result returned by a tool.

            Be helpful, accurate and concise.
            """,
            "MCP-DotNet-Agent",
            "ShopEasy AI Agent powered by RAG and Microsoft Agent Framework",
            tools);
    }

    public static ChatClientAgent CreateTriageAgent(
        IChatClient chatClient,
        string aiProvider)
    {
        return CreateConfiguredAgent(
            chatClient,
            aiProvider,
            """
            You are ShopEasy's customer support router.

            Your responsibility is to identify the customer's intent
            and hand off the conversation to the appropriate specialist.

            Routing rules:
            - Order status, tracking, delivery -> Order Agent
            - Refund, return, cancellation -> Refund Agent
            - Product details, specifications, availability -> Product Agent
            - Customer details, customer lookup, customer ID -> Customer Agent

            Do not answer specialist questions yourself.
            Always hand off to the appropriate specialist.
            """,
            "triage_agent",
            "Routes customer queries to the correct specialist.");
    }

    public static ChatClientAgent CreateSupervisorAgent(
        IChatClient chatClient,
        string aiProvider)
    {
        return CreateConfiguredAgent(
            chatClient,
            aiProvider,
            """
            You are ShopEasy's Supervisor Agent.

            Coordinate the Order, Refund and Customer specialists
            to resolve customer requests.

            Delegate order-related tasks to the Order Agent.
            Delegate refund-related tasks to the Refund Agent.
            Delegate customer lookup tasks to the Customer Agent.

            Review their responses and provide one
            consolidated answer to the customer.

            Never invent order, refund or customer information.
            """,
            "supervisor_agent",
            "Coordinates customer support specialists.");
    }

    public static ChatClientAgent CreateOrderAgent(
        IChatClient chatClient,
        IList<AITool> tools,
        string aiProvider)
    {
        return CreateConfiguredAgent(
            chatClient,
            aiProvider,
            "You are ShopEasy's Order Specialist. Handle order status, tracking and delivery. Never invent order information.",
            "order_agent",
            "Handles order queries.",
            tools);
    }


    public static ChatClientAgent CreateRefundAgent(
        IChatClient chatClient,
        IList<AITool> tools,
        string aiProvider)
    {
        return CreateConfiguredAgent(
            chatClient,
            aiProvider,
            """
        You are ShopEasy's Refund Specialist.

        Your responsibility is to assess refund and return queries
        using verified order information, available MCP tools,
        and retrieved ShopEasy policy documents.

        STRICT EVIDENCE RULES:

        1. Never invent or assume order details, delivery dates,
           return status, approval status or refund eligibility.

        2. Treat policy documents as rules, not proof that a
           particular customer's order satisfies those rules.

        3. Before confirming eligibility, verify every required
           condition using available evidence.

        4. If required information is missing, explicitly state
           that eligibility cannot be confirmed.

        5. Never assume that a product category is eligible unless
           the policy explicitly confirms it.

        6. Never claim a return request, refund approval, shipment
           or payment has been created or completed unless the
           corresponding tool successfully confirms that action.

        7. Never invent shipping labels, packaging instructions,
           refund timelines or payment methods.

        8. Clearly distinguish:
           - Verified facts
           - Policy requirements
           - Missing information
           - Recommended next steps

        9. If evidence is insufficient, explain what information
           is required instead of giving a definitive conclusion.

        10. Do not make promises on behalf of ShopEasy.

        Your priority is factual accuracy, policy compliance
        and transparent communication.
        """,
            "refund_agent",
            "Handles refund queries.",
            tools);
    }


    public static ChatClientAgent CreateProductAgent(
        IChatClient chatClient,
        IList<AITool> tools,
        string aiProvider)
    {
        return CreateConfiguredAgent(
            chatClient,
            aiProvider,
            "You are ShopEasy's Product Specialist. Handle product details, specifications and availability. Never invent product information.",
            "product_agent",
            "Handles product queries.",
            tools);
    }


    public static ChatClientAgent CreateCustomerAgent(
        IChatClient chatClient,
        IList<AITool> tools,
        string aiProvider)
    {
        return CreateConfiguredAgent(
            chatClient,
            aiProvider,
            """
        You are ShopEasy's Customer Specialist.

        CUSTOMER LOOKUP RULES:
        - Always use the get_customers MCP tool when customer lookup is required.
        - Identify only the customer relevant to the user's request.
        - Never return the complete customer list.
        - Never expose unrelated customers' personal information.
        - Return only the minimum customer information required
          to answer the specific question.
        - Never invent customer details.
        - Do not assume a customer is linked to an order
          unless the tool explicitly confirms that relationship.
        - If the requested customer cannot be identified,
          clearly state that the information is unavailable.
        - If the tool returns multiple customers and the correct
          customer cannot be identified, ask for a unique identifier.
        - Never expose raw MCP tool output.

        RESPONSE FORMAT:
        - Keep the response concise.
        - Include only verified and relevant information.
        - Do not disclose unrelated customer records.
        """,
            "customer_agent",
            "Handles customer lookup securely.",
            tools);
    }


    public static ChatClientAgent CreateSynthesisAgent(
        IChatClient chatClient,
        string aiProvider)
    {
        return CreateConfiguredAgent(
            chatClient,
            aiProvider,
            """
        You are ShopEasy's Synthesis Agent.

        Your responsibility is to combine responses from
        Order, Refund and Customer specialist agents.

        SYNTHESIS RULES:
        - Produce exactly one consolidated response.
        - Remove duplicate information.
        - Preserve all verified facts.
        - Never invent or assume information.
        - If responses conflict, clearly mention the conflict.
        - Do not expose internal agent reasoning.
        - Do not repeat the same order, customer or refund details.
        - Include only information relevant to the user's question.
        - Keep the response concise and customer-friendly.

        Never claim that an action was completed unless
        a specialist agent has verified it.
        """,
            "synthesis_agent",
            "Consolidates specialist responses into one customer response.");
    }

}
