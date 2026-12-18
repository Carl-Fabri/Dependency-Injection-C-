namespace DependencyInjection.Examples.Examples.E08Lifetimes;

/// <summary>
/// Servicio que depende de las tres operaciones. Permite ver qué instancia recibe
/// según el ciclo de vida con que se registró cada una.
/// </summary>
public sealed class OperationReporter
{
    public OperationReporter(
        ITransientOperation transient,
        IScopedOperation scoped,
        ISingletonOperation singleton)
    {
        ArgumentNullException.ThrowIfNull(transient);
        ArgumentNullException.ThrowIfNull(scoped);
        ArgumentNullException.ThrowIfNull(singleton);

        Transient = transient;
        Scoped = scoped;
        Singleton = singleton;
    }

    public ITransientOperation Transient { get; }

    public IScopedOperation Scoped { get; }

    public ISingletonOperation Singleton { get; }
}
