using DependencyInjection.Examples.Examples.E05InterfaceInjection;
using DependencyInjection.Examples.Tests.Fakes;

namespace DependencyInjection.Examples.Tests;

public sealed class InterfaceInjectionTests
{
    [Fact]
    public void Ship_BeforeInjection_ThrowsInvalidOperationException()
    {
        var service = new ShippingService();

        Assert.Throws<InvalidOperationException>(() => service.Ship(TestData.Order()));
    }

    [Fact]
    public void InjectInto_ObjectImplementingInterface_ReceivesDependency()
    {
        var fakeSender = new FakeNotificationSender();
        var injector = new SimpleInjector(fakeSender);
        var service = new ShippingService();

        bool injected = injector.InjectInto(service);
        service.Ship(TestData.Order());

        Assert.True(injected);
        Assert.Single(fakeSender.SentMessages);
    }

    [Fact]
    public void InjectInto_ObjectWithoutInterface_ReturnsFalse()
    {
        var injector = new SimpleInjector(new FakeNotificationSender());

        Assert.False(injector.InjectInto(new object()));
    }
}
