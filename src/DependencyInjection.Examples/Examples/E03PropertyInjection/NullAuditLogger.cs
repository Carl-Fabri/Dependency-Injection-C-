namespace DependencyInjection.Examples.Examples.E03PropertyInjection;

/// <summary>
/// Patrón <b>Null Object</b>: implementación que no hace nada.
/// <para>
/// Se usa como valor por defecto ("Local Default") en la inyección por propiedad,
/// así la clase nunca tiene que comprobar <c>if (AuditLogger != null)</c> antes de usarlo.
/// Es un <c>Singleton</c> manual porque no tiene estado: basta una instancia para todos.
/// </para>
/// </summary>
public sealed class NullAuditLogger : IAuditLogger
{
    public static NullAuditLogger Instance { get; } = new();

    private NullAuditLogger()
    {
    }

    public void Log(string entry)
    {
        // Intencionadamente vacío.
    }
}
