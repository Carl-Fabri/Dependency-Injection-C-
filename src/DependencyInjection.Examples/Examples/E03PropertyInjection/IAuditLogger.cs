namespace DependencyInjection.Examples.Examples.E03PropertyInjection;

/// <summary>
/// Registro de auditoría. Es una dependencia OPCIONAL: el generador de reportes
/// funciona perfectamente aunque nadie audite lo que hace.
/// </summary>
public interface IAuditLogger
{
    void Log(string entry);
}
