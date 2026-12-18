namespace DependencyInjection.Examples.Examples.E08Lifetimes;

/// <summary>
/// Operación con un identificador único. Si dos variables tienen el mismo <see cref="OperationId"/>,
/// apuntan a la MISMA instancia; si es distinto, el contenedor creó instancias diferentes.
/// </summary>
public interface IOperation
{
    Guid OperationId { get; }
}

// Una interfaz "marcador" por ciclo de vida, para registrar la misma clase tres veces
// con lifetimes distintos y poder pedir cada una por separado.

/// <summary>Se registrará como Transient.</summary>
public interface ITransientOperation : IOperation;

/// <summary>Se registrará como Scoped.</summary>
public interface IScopedOperation : IOperation;

/// <summary>Se registrará como Singleton.</summary>
public interface ISingletonOperation : IOperation;

/// <summary>Implementación única: genera un Guid nuevo cada vez que se CONSTRUYE.</summary>
public sealed class Operation : ITransientOperation, IScopedOperation, ISingletonOperation
{
    public Guid OperationId { get; } = Guid.NewGuid();

    /// <summary>Primeros 8 caracteres del Guid, suficientes para comparar en consola.</summary>
    public override string ToString() => OperationId.ToString()[..8];
}
