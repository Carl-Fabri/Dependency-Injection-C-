namespace DependencyInjection.Examples.Examples.E09KeyedServices;

/// <summary>
/// Claves de los servicios con nombre. Centralizarlas en constantes evita
/// "cadenas mágicas" repetidas y errores tipográficos difíciles de detectar.
/// </summary>
public static class NotificationChannels
{
    public const string Email = "email";

    public const string Sms = "sms";
}
