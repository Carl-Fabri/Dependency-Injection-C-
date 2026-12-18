using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E05InterfaceInjection;

/// <summary>
/// Interfaz de INYECCIÓN. Quien la implementa declara: "puedo recibir un INotificationSender".
/// <para>
/// En la inyección por interfaz, es la propia dependencia (o el inyector) quien llama a este
/// método. Fue popularizada por frameworks antiguos de Java (Avalon); hoy en .NET es poco común,
/// pero conviene conocerla porque es uno de los tipos "clásicos" descritos por Martin Fowler (2004).
/// </para>
/// </summary>
public interface INotificationSenderAware
{
    void InjectNotificationSender(INotificationSender notificationSender);
}
