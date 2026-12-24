# ShopEasy – Router Pattern

## 1. Objective

Implement multi-agent routing using Microsoft Agent Framework (MAF), where a Triage Agent identifies customer intent and delegates requests to specialized agents.

## 2. Architecture

```text
             Customer Query
                   |
              Triage Agent
                   |
       +-----------+-----------+
       |           |           |
   Order Agent  Refund Agent  Product Agent
       |
       +------ Customer Agent

```

## 3. Agent Responsibilities

| Agent | Responsibility |
|---|---|
| Triage Agent | Intent classification and routing |
| Order Agent | Order status, tracking and delivery |
| Refund Agent | Refund, return and cancellation |
| Product Agent | Product details and availability |
| Customer Agent | Customer lookup and profile details |

## 4. Technology

- .NET 10
- Microsoft Agent Framework 1.28.0
- MAF Handoff Orchestration
- Microsoft.Extensions.AI
- Model Context Protocol (MCP)
- Azure Functions
- Azure AI Search (RAG)

## 5. Implementation

- `RouterOrchestration.cs` creates specialist agents.
- `AgentWorkflowBuilder` configures handoffs.
- `WithHandoffs()` defines available specialists.
- `WithAutonomousMode()` configures autonomous routing.
- MCP tools are discovered using `McpClient.ListToolsAsync()`.
- RAG context is added before workflow execution.

## 6. Testing Results

| Scenario | Result |
|---|---|
| Order routing | Passed |
| Refund routing | Passed |
| Product routing | Passed |
| Customer routing | Passed |
| MCP tool discovery | Passed |
| Azure MCP endpoint communication | Passed |
| Customer lookup response | Passed |

Customer lookup test returned:

**Rahul Sharma | rahul@example.com | Delhi**

Note: Dedicated MCP tool-handler invocation and response telemetry correlation remains a separate verification item.

## 7. Key Learning

- Separation of routing and business responsibilities.
- Multi-agent handoff using MAF.
- MCP integration for external tools.
- RAG and MCP working together.
- Workflow execution monitoring.

**Status:** Router implementation functionally validated. Further improvements include agent-specific tool access, structured telemetry and database-backed customer lookup.