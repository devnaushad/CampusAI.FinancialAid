using CampusAI.FinancialAid.Agents.Submission;
using CampusAI.FinancialAid.Application.Abstractions.Agents.Submission;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusAI.FinancialAid.Agents
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAgents(this IServiceCollection services)
        {
            services.AddScoped<IFinancialAidSubmissionAgent, FinancialAidSubmissionAgent>();
            return services;
        }
    }
}
