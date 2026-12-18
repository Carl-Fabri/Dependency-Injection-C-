using DependencyInjection.Examples.Common;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjection.Examples.Examples.E06ServiceLocator;

/// <summary>Muestra por qué el Service Locator esconde errores hasta tiempo de ejecución.</summary>
public sealed class ServiceLocatorExample : IExample
{
    public int Number => 6;

    public string Title => "Anti-patrón: Service Locator";

    public void Run()
    {
        ConsoleWriter.Step("Contenedor SIN registrar INotificationSender; el servicio se crea sin problemas...");
        using ServiceProvider emptyProvider = new ServiceCollection().BuildServiceProvider();
        var service = new OrderServiceWithLocator(emptyProvider);
        ConsoleWriter.Detail("OrderServiceWithLocator creado. Nada indica que le falta algo.");

        ConsoleWriter.Step("...pero falla al usarlo, lejos de donde está el verdadero error:");
        try
        {
            service.PlaceOrder(SampleData.Order);
        }
        catch (InvalidOperationException ex)
        {
            ConsoleWriter.Warning(ex.Message);
        }

        ConsoleWriter.Success("Con inyección por constructor, el contenedor habría avisado al construir el objeto.");
    }
}
