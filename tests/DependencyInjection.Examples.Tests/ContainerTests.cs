using DependencyInjection.Examples.Common;
using DependencyInjection.Examples.Examples.E02ConstructorInjection;
using DependencyInjection.Examples.Examples.E07ContainerBasics;
using DependencyInjection.Examples.Examples.E08Lifetimes;
using DependencyInjection.Examples.Examples.E09KeyedServices;
using DependencyInjection.Examples.Tests.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjection.Examples.Tests;

/// <summary>Pruebas del contenedor: registros, ciclos de vida y servicios con clave.</summary>
public sealed class ContainerTests
{
    private static readonly ServiceProviderOptions StrictOptions = new() { ValidateOnBuild = true, ValidateScopes = true };

    [Fact]
    public void Container_ResolvesLastRegistration_AndEnumerableReturnsAll()
    {
        using ServiceProvider provider = new ServiceCollection().AddOrderNotifications().BuildServiceProvider(StrictOptions);

        Assert.IsType<SmsNotificationSender>(provider.GetRequiredService<INotificationSender>());
        Assert.Equal(2, provider.GetServices<INotificationSender>().Count());
    }

    [Fact]
    public void Registration_CanBeReplacedByFake_InTests()
    {
        // Técnica habitual en pruebas de integración: reutilizar los registros reales
        // y sustituir solo la dependencia externa por un fake.
        var fakeSender = new FakeNotificationSender();
        IServiceCollection services = new ServiceCollection().AddOrderNotifications();
        services.AddSingleton<INotificationSender>(fakeSender); // el último registro gana

        using ServiceProvider provider = services.BuildServiceProvider(StrictOptions);
        provider.GetRequiredService<OrderService>().PlaceOrder(TestData.Order());

        Assert.Single(fakeSender.SentMessages);
    }

    [Fact]
    public void Lifetimes_BehaveAsExpected()
    {
        using ServiceProvider provider = new ServiceCollection().AddLifetimeDemo().BuildServiceProvider(StrictOptions);

        using IServiceScope scopeA = provider.CreateScope();
        using IServiceScope scopeB = provider.CreateScope();

        // Transient: instancia nueva en cada resolución.
        Assert.NotSame(
            scopeA.ServiceProvider.GetRequiredService<ITransientOperation>(),
            scopeA.ServiceProvider.GetRequiredService<ITransientOperation>());

        // Scoped: misma instancia dentro del scope, distinta entre scopes.
        IScopedOperation scopedA = scopeA.ServiceProvider.GetRequiredService<IScopedOperation>();
        Assert.Same(scopedA, scopeA.ServiceProvider.GetRequiredService<IScopedOperation>());
        Assert.NotSame(scopedA, scopeB.ServiceProvider.GetRequiredService<IScopedOperation>());

        // Singleton: misma instancia siempre.
        Assert.Same(
            scopeA.ServiceProvider.GetRequiredService<ISingletonOperation>(),
            scopeB.ServiceProvider.GetRequiredService<ISingletonOperation>());
    }

    [Fact]
    public void ResolvingScopedFromRootProvider_ThrowsWhenScopesAreValidated()
    {
        using ServiceProvider provider = new ServiceCollection().AddLifetimeDemo().BuildServiceProvider(StrictOptions);

        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IScopedOperation>());
    }

    [Fact]
    public void CaptiveDependency_IsDetectedOnBuild()
    {
        IServiceCollection services = new ServiceCollection()
            .AddLifetimeDemo()
            .AddSingleton<CaptiveDependencyCache>();

        Assert.Throws<AggregateException>(() => services.BuildServiceProvider(StrictOptions));
    }

    [Fact]
    public void KeyedService_InjectsImplementationRegisteredWithThatKey()
    {
        var fakeSms = new FakeNotificationSender();
        var services = new ServiceCollection();
        services.AddKeyedTransient<INotificationSender, EmailNotificationSender>(NotificationChannels.Email);
        services.AddKeyedSingleton<INotificationSender>(NotificationChannels.Sms, fakeSms);
        services.AddTransient<UrgentAlertService>();

        using ServiceProvider provider = services.BuildServiceProvider(StrictOptions);
        provider.GetRequiredService<UrgentAlertService>().SendAlert(TestData.Customer, "prueba");

        var sent = Assert.Single(fakeSms.SentMessages);
        Assert.StartsWith("URGENTE", sent.Message, StringComparison.Ordinal);
    }
}
