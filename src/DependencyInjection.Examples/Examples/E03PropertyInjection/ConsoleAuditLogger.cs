using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E03PropertyInjection;

/// <summary>Implementación real de auditoría que escribe en consola.</summary>
public sealed class ConsoleAuditLogger : IAuditLogger
{
    public void Log(string entry) => ConsoleWriter.Detail($"[AUDITORÍA {DateTime.Now:HH:mm:ss}] {entry}");
}
