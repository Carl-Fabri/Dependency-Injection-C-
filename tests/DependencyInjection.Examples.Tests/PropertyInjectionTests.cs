using DependencyInjection.Examples.Examples.E03PropertyInjection;
using DependencyInjection.Examples.Tests.Fakes;

namespace DependencyInjection.Examples.Tests;

public sealed class PropertyInjectionTests
{
    [Fact]
    public void AuditLogger_WhenNotInjected_DefaultsToNullObject()
    {
        var generator = new SalesReportGenerator();

        Assert.Same(NullAuditLogger.Instance, generator.AuditLogger);
    }

    [Fact]
    public void Generate_WithInjectedLogger_WritesAuditEntry()
    {
        var fakeLogger = new FakeAuditLogger();
        var generator = new SalesReportGenerator { AuditLogger = fakeLogger };

        string report = generator.Generate([TestData.Order(100m), TestData.Order(50m)]);

        Assert.Single(fakeLogger.Entries);
        Assert.Contains("Pedidos: 2", report, StringComparison.Ordinal);
    }

    [Fact]
    public void AuditLogger_SetToNull_ThrowsArgumentNullException()
    {
        var generator = new SalesReportGenerator();

        Assert.Throws<ArgumentNullException>(() => generator.AuditLogger = null!);
    }
}
