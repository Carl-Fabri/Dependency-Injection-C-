using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E08Lifetimes;

/// <summary>
/// Simula una "unidad de trabajo" (como un DbContext de Entity Framework, que se registra Scoped).
/// Implementa <see cref="IDisposable"/> para mostrar que el CONTENEDOR libera los recursos
/// de los servicios que él creó cuando termina su scope. ¡No hay que llamar a Dispose a mano!
/// </summary>
public sealed class ScopedUnitOfWork : IDisposable
{
    private readonly Guid _id = Guid.NewGuid();

    public void Dispose() => ConsoleWriter.Detail($"ScopedUnitOfWork {_id.ToString()[..8]} liberado (Dispose) al cerrar el scope.");
}
