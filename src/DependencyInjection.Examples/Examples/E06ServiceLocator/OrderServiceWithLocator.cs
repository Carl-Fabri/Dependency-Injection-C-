using DependencyInjection.Examples.Common;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjection.Examples.Examples.E06ServiceLocator;

/// <summary>
/// ANTI-PATRÓN: SERVICE LOCATOR.
/// <para>
/// Parece inyección de dependencias, pero NO lo es: la clase recibe el contenedor completo
/// (<see cref="IServiceProvider"/>) y ella misma "busca" (localiza) lo que necesita.
/// Es decir, vuelve a ser la clase la que PIDE sus dependencias en lugar de RECIBIRLAS.
/// </para>
/// <para><b>Problemas:</b></para>
/// <list type="bullet">
///   <item>Dependencias ocultas: el constructor dice "necesito IServiceProvider", lo que en la
///         práctica significa "puedo necesitar cualquier cosa".</item>
///   <item>Errores en tiempo de ejecución en lugar de al construir el objeto: si falta un registro,
///         solo lo descubres cuando se ejecuta este método concreto.</item>
///   <item>Pruebas más difíciles: hay que montar un contenedor falso en cada test.</item>
///   <item>Acopla el código de negocio a la librería de DI.</item>
/// </list>
/// <para>
/// <b>Uso aceptable:</b> en la infraestructura (Composition Root, factorías, middlewares,
/// servicios en segundo plano que crean scopes con <c>IServiceScopeFactory</c>), nunca en el dominio.
/// </para>
/// </summary>
public sealed class OrderServiceWithLocator
{
    private readonly IServiceProvider _serviceProvider;

    public OrderServiceWithLocator(IServiceProvider serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        _serviceProvider = serviceProvider;
    }

    public void PlaceOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        // ❌ La dependencia se "localiza" en tiempo de ejecución.
        INotificationSender sender = _serviceProvider.GetRequiredService<INotificationSender>();
        sender.Send(order.Customer, $"Tu pedido #{order.Id} por {order.Total:C} fue registrado.");
    }
}
