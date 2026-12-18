namespace DependencyInjection.Examples.Common;

/// <summary>
/// ABSTRACCIÓN de un canal de notificación.
/// <para>
/// Es la pieza clave de todo el proyecto: las clases de negocio dependen de esta
/// interfaz y no de una implementación concreta (EmailNotificationSender, SmsNotificationSender...).
/// Esto es el <b>Principio de Inversión de Dependencias</b> (la "D" de SOLID):
/// "los módulos de alto nivel no deben depender de módulos de bajo nivel; ambos deben depender de abstracciones".
/// </para>
/// <para>
/// La <b>inyección de dependencias</b> es la técnica que usamos para entregar
/// (inyectar) una implementación concreta de esta interfaz a quien la necesite.
/// </para>
/// </summary>
public interface INotificationSender
{
    /// <summary>Nombre del canal, útil para mostrarlo por consola (por ejemplo "Email" o "SMS").</summary>
    string Channel { get; }

    /// <summary>Envía un mensaje al cliente por este canal.</summary>
    /// <param name="customer">Destinatario. Cada canal decide qué dato usar (email, teléfono...).</param>
    /// <param name="message">Texto a enviar.</param>
    void Send(Customer customer, string message);
}
