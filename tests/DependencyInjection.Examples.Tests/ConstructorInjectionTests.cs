using DependencyInjection.Examples.Examples.E02ConstructorInjection;
using DependencyInjection.Examples.Tests.Fakes;

namespace DependencyInjection.Examples.Tests;

/// <summary>
/// Pruebas de <see cref="OrderService"/>. Gracias a la inyección por constructor,
/// le pasamos un fake y verificamos su comportamiento sin efectos secundarios reales.
/// Estructura de cada test: Arrange (preparar) / Act (actuar) / Assert (verificar).
/// </summary>
public sealed class ConstructorInjectionTests
{
    [Fact]
    public void PlaceOrder_SendsConfirmationThroughInjectedSender()
    {
        // Arrange
        var fakeSender = new FakeNotificationSender();
        var service = new OrderService(fakeSender);

        // Act
        service.PlaceOrder(TestData.Order());

        // Assert
        var sent = Assert.Single(fakeSender.SentMessages);
        Assert.Equal(TestData.Customer, sent.Customer);
        Assert.Contains("#42", sent.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Constructor_WithNullDependency_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new OrderService(null!));
    }
}
