using CampusAI.FinancialAid.Application.Features.Chat;
using Microsoft.Extensions.DependencyInjection;

namespace CampusAI.FinancialAid.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ChatService>();
        return services;
    }
}
