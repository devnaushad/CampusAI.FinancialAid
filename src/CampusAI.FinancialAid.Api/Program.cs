using Azure.AI.OpenAI;
using Azure.Identity;
using CampusAI.FinancialAid.Agents;
using CampusAI.FinancialAid.Application;
using CampusAI.FinancialAid.Infrastructure;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
    .AddApplication()
    .AddAgents()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddSingleton<IChatClient>(sp =>
{
    var endpoint = new Uri(builder.Configuration["Foundry:Endpoint"]!);
    var deployment = builder.Configuration["Foundry:ChatDeployment"]!;
    return new AzureOpenAIClient(endpoint, new DefaultAzureCredential())
        .GetChatClient(deployment)
        .AsIChatClient();
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }))
    .WithName("Health");

app.MapControllers();

app.Run();

public partial class Program;
