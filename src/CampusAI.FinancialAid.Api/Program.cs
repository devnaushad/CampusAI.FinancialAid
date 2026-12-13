using CampusAI.FinancialAid.Agents;
using CampusAI.FinancialAid.Application;
using CampusAI.FinancialAid.Infrastructure;
using CampusAI.LlmProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
    .AddApplication()
    .AddAgents()
    .AddInfrastructure(builder.Configuration)
    .AddLlmProviders(builder.Configuration);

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
