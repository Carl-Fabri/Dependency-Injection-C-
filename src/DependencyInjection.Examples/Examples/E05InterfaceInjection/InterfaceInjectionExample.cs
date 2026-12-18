using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E05InterfaceInjection;

/// <summary>Demuestra la inyección por interfaz con un inyector hecho a mano.</summary>
public sealed class InterfaceInjectionExample : IExample
{
    public int Number => 5;

    public string Title => "Inyección por interfaz (tipo clásico, poco usado hoy)";

    public void Run()
    {
        var injector = new SimpleInjector(new SmsNotificationSender());
        var shippingService = new ShippingService();

        ConsoleWriter.Step("Usar el servicio ANTES de inyectar provoca un error controlado:");
        try
        {
            shippingService.Ship(SampleData.Order);
        }
        catch (InvalidOperationException ex)
        {
            ConsoleWriter.Warning(ex.Message);
        }

        ConsoleWriter.Step("El inyector detecta la interfaz INotificationSenderAware y entrega la dependencia:");
        bool injected = injector.InjectInto(shippingService);
        ConsoleWriter.Detail($"¿Se inyectó? {injected}");
        shippingService.Ship(SampleData.Order);

        ConsoleWriter.Success("Funciona, pero es intrusiva: por eso se prefiere la inyección por constructor.");
    }
}
