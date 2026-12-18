using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E02ConstructorInjection;

/// <summary>
/// Demuestra la inyección por constructor hecha "a mano" (lo que se conoce como <b>Pure DI</b>
/// o DI manual), sin ningún contenedor. El contenedor llega en el ejemplo 07.
/// </summary>
public sealed class ConstructorInjectionExample : IExample
{
    public int Number => 2;

    public string Title => "Inyección por constructor (recomendada)";

    public void Run()
    {
        // Este método actúa como "Composition Root": el ÚNICO lugar donde decidimos
        // qué implementación concreta se usa. El resto del código solo conoce interfaces.
        ConsoleWriter.Step("Inyectamos un EmailNotificationSender:");
        var emailOrderService = new OrderService(new EmailNotificationSender());
        emailOrderService.PlaceOrder(SampleData.Order);

        ConsoleWriter.Step("Mismo OrderService, ahora con SmsNotificationSender (sin modificar la clase):");
        var smsOrderService = new OrderService(new SmsNotificationSender());
        smsOrderService.PlaceOrder(SampleData.Order);

        ConsoleWriter.Success("La clase quedó abierta a extensión y cerrada a modificación.");
    }
}
