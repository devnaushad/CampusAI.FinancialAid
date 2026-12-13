using CampusAI.FinancialAid.Application.Abstractions.Persistence.Submission;
using CampusAI.FinancialAid.Application.Abstractions.Services;
using CampusAI.FinancialAid.Infrastructure.Agents;
using CampusAI.FinancialAid.Infrastructure.Persistence.Submission;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CampusAI.FinancialAid.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.AddSingleton<IChatAgent, FoundryChatAgent>();
        services.AddScoped<IFinancialAidSubmissionRepository, FinancialAidSubmissionRepository>();
        return services;
    }
}
