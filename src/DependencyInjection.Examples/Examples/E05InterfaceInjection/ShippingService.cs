using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E05InterfaceInjection;

/// <summary>
/// INYECCIÓN POR INTERFAZ (Interface Injection).
/// <para>
/// La clase implementa <see cref="INotificationSenderAware"/> y así "anuncia" que acepta la dependencia.
/// Un inyector externo (<see cref="SimpleInjector"/>) detecta esa interfaz y le entrega la dependencia.
/// </para>
/// <para><b>Desventajas:</b> es intrusiva (la clase debe implementar una interfaz solo para
/// recibir dependencias), el objeto puede usarse antes de recibirla y se necesita una
/// interfaz por cada tipo de dependencia. Por eso en .NET moderno se prefiere el constructor.</para>
/// </summary>
public sealed class ShippingService : INotificationSenderAware
{
    private INotificationSender? _notificationSender;

    public void InjectNotificationSender(INotificationSender notificationSender)
    {
        ArgumentNullException.ThrowIfNull(notificationSender);
        _notificationSender = notificationSender;
    }

    public void Ship(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        // Como la dependencia llega DESPUÉS de construir el objeto, debemos comprobar que existe.
        INotificationSender sender = _notificationSender
            ?? throw new InvalidOperationException(
                $"{nameof(ShippingService)} no ha recibido un {nameof(INotificationSender)}. " +
                $"Llama antes a {nameof(InjectNotificationSender)}.");

        sender.Send(order.Customer, $"Tu pedido #{order.Id} ya fue enviado.");
    }
}
