# CampusAI Financial Aid

A .NET 10 Clean Architecture solution for a financial aid service. It includes a Foundry-backed general chat endpoint and a separate submission-agent project; the generic chat does not submit requests or access student records.

## Solution structure

```text
src/
  CampusAI.FinancialAid.Domain/          # Enterprise rules and domain model; no project dependencies
  CampusAI.FinancialAid.Application/     # Use cases and application contracts; depends on Domain
  CampusAI.FinancialAid.Infrastructure/  # External systems and persistence implementations
  CampusAI.FinancialAid.Agents/          # Financial-aid agent implementation; depends on Application/Domain
  CampusAI.FinancialAid.Api/             # HTTP entry point; composition root

tests/
  CampusAI.FinancialAid.Domain.Tests/    # Domain unit tests
```

Dependency direction: `Api -> Application/Infrastructure`, `Infrastructure -> Application/Domain`, and `Agents -> Application/Domain`. Domain remains independent of frameworks and infrastructure. Keep business rules in Domain/Application and use Infrastructure only to implement application-owned abstractions.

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

The endpoint delegates to the Application `IChatAgent` abstraction and uses Azure AI Foundry for general financial-aid information. Configure `Foundry:Endpoint` and `Foundry:ChatDeployment`; Azure credentials are provided by `DefaultAzureCredential`. Conversation history is held in process memory for 30 minutes and is lost when the API restarts, so this setup is intended for development or single-instance use. This generic chat does not collect or submit applications and does not access student records. Messages must be 1–4000 characters.
