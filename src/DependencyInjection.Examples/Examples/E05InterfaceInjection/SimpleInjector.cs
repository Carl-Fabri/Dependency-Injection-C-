using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E05InterfaceInjection;

/// <summary>
/// Inyector mínimo, escrito a mano con fines didácticos.
/// Recorre objetos y, si implementan la interfaz de inyección, les entrega la dependencia.
/// (No confundir con la librería de terceros "Simple Injector").
/// </summary>
public sealed class SimpleInjector
{
    private readonly INotificationSender _notificationSender;

    public SimpleInjector(INotificationSender notificationSender)
    {
        ArgumentNullException.ThrowIfNull(notificationSender);
        _notificationSender = notificationSender;
    }

    /// <summary>Inyecta la dependencia si el objeto la "acepta" a través de la interfaz.</summary>
    /// <returns><c>true</c> si se inyectó; <c>false</c> si el objeto no implementa la interfaz.</returns>
    public bool InjectInto(object target)
    {
        ArgumentNullException.ThrowIfNull(target);

        if (target is INotificationSenderAware aware)
        {
            aware.InjectNotificationSender(_notificationSender);
            return true;
        }

        return false;
    }
}
