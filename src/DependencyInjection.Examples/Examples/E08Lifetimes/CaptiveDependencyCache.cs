namespace DependencyInjection.Examples.Examples.E08Lifetimes;

/// <summary>
/// ERROR CLÁSICO: "dependencia cautiva" (Captive Dependency).
/// <para>
/// Si este servicio se registra como Singleton y recibe un servicio Scoped, el Scoped quedaría
/// "atrapado" dentro del Singleton para siempre: se reutilizaría entre peticiones/usuarios
/// (imagina un DbContext compartido por todos los usuarios: errores de concurrencia y datos mezclados).
/// </para>
/// <para>
/// Regla: un servicio solo debe depender de servicios con un ciclo de vida IGUAL o MÁS LARGO.
/// Singleton → solo Singleton. Scoped → Scoped o Singleton. Transient → cualquiera.
/// </para>
/// </summary>
public sealed class CaptiveDependencyCache
{
    public CaptiveDependencyCache(IScopedOperation scopedOperation)
    {
        ArgumentNullException.ThrowIfNull(scopedOperation);
        ScopedOperation = scopedOperation;
    }

    public IScopedOperation ScopedOperation { get; }
}
