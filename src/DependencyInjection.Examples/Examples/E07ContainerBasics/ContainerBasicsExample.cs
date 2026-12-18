using DependencyInjection.Examples.Examples.E02ConstructorInjection;
using DependencyInjection.Examples.Examples.E04MethodInjection;
using DependencyInjection.Examples.Common;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjection.Examples.Examples.E07ContainerBasics;

/// <summary>
/// Demuestra el contenedor oficial de .NET: <c>Microsoft.Extensions.DependencyInjection</c>.
/// <para>
/// Un contenedor IoC (Inversion of Control) automatiza lo que en el ejemplo 02 hicimos a mano:
/// conoce los registros, construye los objetos, resuelve sus dependencias de forma recursiva
/// y gestiona su ciclo de vida.
/// </para>
/// </summary>
public sealed class ContainerBasicsExample : IExample
{
    public int Number => 7;

    public string Title => "Contenedor de DI de .NET: registro y resolución";

    public void Run()
    {
        // ---- FASE 1: REGISTRO ------------------------------------------------------------
        // Describimos QUÉ implementación corresponde a cada abstracción.
        var services = new ServiceCollection();
        services.AddOrderNotifications();

        // ---- FASE 2: CONSTRUCCIÓN DEL PROVEEDOR -------------------------------------------
        // ValidateOnBuild comprueba al arrancar que TODO lo registrado se puede construir.
        // ValidateScopes detecta usos incorrectos de servicios Scoped (ver ejemplo 08).
        // ASP.NET Core activa ambas automáticamente en el entorno Development.
        var options = new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true };
        using ServiceProvider provider = services.BuildServiceProvider(options);

        // ---- FASE 3: RESOLUCIÓN ----------------------------------------------------------
        // Pedimos el objeto de "nivel superior"; el contenedor crea todo el grafo por nosotros.
        // En una app real esto lo hace el framework (por ejemplo, al crear un Controller).
        ConsoleWriter.Step("Resolvemos OrderService: el contenedor inyecta su INotificationSender automáticamente.");
        ConsoleWriter.Detail("(Al haber dos registros, se inyecta el ÚLTIMO: SMS)");
        OrderService orderService = provider.GetRequiredService<OrderService>();
        orderService.PlaceOrder(SampleData.Order);

        ConsoleWriter.Step("Resolvemos BroadcastNotifier, que recibe IEnumerable<INotificationSender>:");
        BroadcastNotifier broadcaster = provider.GetRequiredService<BroadcastNotifier>();
        ConsoleWriter.Detail($"Canales inyectados: {broadcaster.ChannelCount}");
        broadcaster.Broadcast(SampleData.Customer, "¡Oferta especial solo por hoy!");

        ConsoleWriter.Step("Servicio registrado con una factoría:");
        IDiscountPolicy policy = provider.GetRequiredService<IDiscountPolicy>();
        ConsoleWriter.Detail($"Política: {policy.Name}");

        ConsoleWriter.Step("GetService vs GetRequiredService con un servicio NO registrado:");
        object? missing = provider.GetService(typeof(TimeZoneInfo));
        ConsoleWriter.Detail($"GetService devuelve: {(missing is null ? "null" : missing.ToString())}");
        ConsoleWriter.Detail("GetRequiredService lanzaría InvalidOperationException (preferible: falla rápido).");

        ConsoleWriter.Success("El código de negocio no sabe que existe un contenedor: solo recibe interfaces.");
    }
}
