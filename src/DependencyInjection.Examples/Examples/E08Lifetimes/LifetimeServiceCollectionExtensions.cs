using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjection.Examples.Examples.E08Lifetimes;

/// <summary>Registros del ejemplo de ciclos de vida.</summary>
public static class LifetimeServiceCollectionExtensions
{
    public static IServiceCollection AddLifetimeDemo(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // TRANSIENT: una instancia NUEVA cada vez que se pide (o se inyecta).
        //   Ideal para servicios ligeros y sin estado.
        services.AddTransient<ITransientOperation, Operation>();

        // SCOPED: una instancia por SCOPE. En ASP.NET Core, cada petición HTTP es un scope.
        //   Ideal para DbContext, unidad de trabajo, datos del usuario de la petición actual.
        services.AddScoped<IScopedOperation, Operation>();

        // SINGLETON: UNA sola instancia para toda la vida de la aplicación.
        //   Ideal para cachés, configuración, clientes HTTP compartidos. Debe ser thread-safe.
        services.AddSingleton<ISingletonOperation, Operation>();

        services.AddTransient<OperationReporter>();
        services.AddScoped<ScopedUnitOfWork>();

        return services;
    }
}
