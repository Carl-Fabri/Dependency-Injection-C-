namespace DependencyInjection.Examples.Common;

/// <summary>
/// Implementación CONCRETA que "envía" correos.
/// En un proyecto real usaría SMTP, SendGrid, Amazon SES, etc.; aquí solo escribe en consola
/// para que el ejemplo sea fácil de ejecutar.
/// </summary>
public sealed class EmailNotificationSender : INotificationSender
{
    /// <inheritdoc />
    public string Channel => "Email";

    /// <inheritdoc />
    public void Send(Customer customer, string message)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ConsoleWriter.Detail($"[Email -> {customer.Email}] {message}");
    }
}
