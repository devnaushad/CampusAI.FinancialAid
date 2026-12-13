using System.Reflection;

namespace CampusAI.FinancialAid.Domain.Tests;

public class ArchitectureTests
{
    [Fact]
    public void DomainDoesNotDependOnOtherApplicationLayers()
    {
        var dependencies = Assembly.Load("CampusAI.FinancialAid.Domain")
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name);

        Assert.DoesNotContain("CampusAI.FinancialAid.Application", dependencies);
        Assert.DoesNotContain("CampusAI.FinancialAid.Infrastructure", dependencies);
        Assert.DoesNotContain("CampusAI.FinancialAid.Api", dependencies);
    }
}
