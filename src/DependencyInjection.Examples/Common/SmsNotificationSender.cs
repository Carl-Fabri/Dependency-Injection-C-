namespace DependencyInjection.Examples.Common;

/// <summary>
/// Otra implementación CONCRETA de <see cref="INotificationSender"/>.
/// Gracias a la abstracción, podemos intercambiarla por <see cref="EmailNotificationSender"/>
/// sin modificar ni una línea de las clases que la consumen.
/// </summary>
public sealed class SmsNotificationSender : INotificationSender
{
    /// <inheritdoc />
    public string Channel => "SMS";

    /// <inheritdoc />
    public void Send(Customer customer, string message)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ConsoleWriter.Detail($"[SMS -> {customer.Phone}] {message}");
    }
}
