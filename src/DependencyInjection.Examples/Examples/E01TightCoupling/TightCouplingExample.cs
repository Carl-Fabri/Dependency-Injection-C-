using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E01TightCoupling;

/// <summary>Muestra el problema que la inyección de dependencias viene a resolver.</summary>
public sealed class TightCouplingExample : IExample
{
    public int Number => 1;

    public string Title => "El problema: acoplamiento fuerte (sin inyección)";

    public void Run()
    {
        ConsoleWriter.Step("El servicio crea su propio EmailNotificationSender con 'new':");

        var service = new TightlyCoupledOrderService();
        service.PlaceOrder(SampleData.Order);

        ConsoleWriter.Warning("Funciona, pero no podemos cambiar a SMS sin editar la clase.");
        ConsoleWriter.Warning("Tampoco podemos probarla sin enviar un correo 'real'.");
        ConsoleWriter.Warning("Su constructor no revela que depende de un servicio de correo.");
    }
}
