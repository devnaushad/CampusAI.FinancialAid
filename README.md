# CampusAI Financial Aid

A .NET 10 Clean Architecture solution for a financial aid service. It includes a Foundry-backed general chat endpoint and a separate submission-agent project; the generic chat does not submit requests or access student records.

## Solution structure

```text
src/
  CampusAI.FinancialAid.Domain/          # Enterprise rules and domain model; no project dependencies
  CampusAI.FinancialAid.Application/     # Use cases and application contracts; depends on Domain
  CampusAI.FinancialAid.Infrastructure/  # External systems and persistence implementations
  CampusAI.FinancialAid.Agents/          # Financial-aid agent implementation; depends on Application/Domain
  CampusAI.LlmProviders/                  # Provider clients and IChatClient registration
  CampusAI.FinancialAid.Api/             # HTTP entry point; composition root

tests/
  CampusAI.FinancialAid.Domain.Tests/    # Domain unit tests
```

Dependency direction: `Api -> Application/Infrastructure/LlmProviders`, `Infrastructure -> Application/Domain`, `Agents -> Application/Domain`, and `LlmProviders -> Microsoft.Extensions.AI`. Domain remains independent of frameworks and infrastructure. Provider-specific SDK dependencies are isolated in `CampusAI.LlmProviders`.

## Requirements

- .NET 10 SDK

## Build and run

```powershell
dotnet restore CampusAI.FinancialAid.slnx
dotnet build CampusAI.FinancialAid.slnx
dotnet run --project src/CampusAI.FinancialAid.Api
```

The API exposes `GET /health` and `POST /api/chat`. Swagger UI is available at `/swagger` in the Development environment. Add tests with `dotnet test CampusAI.FinancialAid.slnx`.

### Chat endpoint

Send a message and optionally include a conversation ID to continue an existing conversation:

```http
POST /api/chat
Content-Type: application/json

{
  "message": "What financial aid options are available?",
  "conversationId": null
}
```

The endpoint delegates to the Application `IChatAgent` abstraction. The `CampusAI.LlmProviders` library supplies its provider-neutral `IChatClient`; select a provider with `Llm:Provider`:

- `AzureFoundry` (development default): set `Foundry:Endpoint` and `Foundry:ChatDeployment`. Authentication uses `DefaultAzureCredential`.
- `OpenAI`: set `OpenAI:Model` and provide `OpenAI:ApiKey` through user secrets or the `OpenAI__ApiKey` environment variable.
- `Ollama`: set `Ollama:Endpoint` (for example `http://localhost:11434`) and `Ollama:Model`.
- `OpenAICompatible`: set `OpenAICompatible:Endpoint`, `OpenAICompatible:Model`, and `OpenAICompatible:ApiKey` for providers exposing an OpenAI-compatible chat endpoint.

To switch providers, change only `Llm:Provider` and configure that provider's settings. For example, set `Llm__Provider=Ollama` as an environment variable to use Ollama without editing application code. To add another provider, add its SDK adapter in `CampusAI.LlmProviders` and return it as `IChatClient`.

Conversation history is held in process memory for 30 minutes and is lost when the API restarts, so this setup is intended for development or single-instance use. This generic chat does not collect or submit applications and does not access student records. Messages must be 1–4000 characters.
