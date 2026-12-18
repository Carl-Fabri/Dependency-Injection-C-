using DependencyInjection.Examples.Common;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjection.Examples.Examples.E09KeyedServices;

/// <summary>
/// Consumidor de un SERVICIO CON CLAVE (Keyed Service, disponible desde .NET 8).
/// <para>
/// Cuando hay varias implementaciones de la misma interfaz y una clase necesita UNA concreta,
/// el atributo <see cref="FromKeyedServicesAttribute"/> le indica al contenedor cuál inyectar.
/// Sigue siendo inyección por constructor: la clase no conoce la implementación, solo la clave.
/// </para>
/// <para>
/// Aquí además usamos un <b>constructor primario</b> (C# 12), una forma más concisa
/// de escribir la inyección por constructor.
/// </para>
/// </summary>
public sealed class UrgentAlertService([FromKeyedServices(NotificationChannels.Sms)] INotificationSender smsSender)
{
    private readonly INotificationSender _smsSender = smsSender ?? throw new ArgumentNullException(nameof(smsSender));

    public string Channel => _smsSender.Channel;

    public void SendAlert(Customer customer, string alert) => _smsSender.Send(customer, $"URGENTE: {alert}");
}
