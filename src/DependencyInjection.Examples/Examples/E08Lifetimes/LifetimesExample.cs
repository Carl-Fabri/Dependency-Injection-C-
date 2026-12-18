using DependencyInjection.Examples.Common;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjection.Examples.Examples.E08Lifetimes;

/// <summary>Demuestra los tres ciclos de vida: Transient, Scoped y Singleton.</summary>
public sealed class LifetimesExample : IExample
{
    public int Number => 8;

    public string Title => "Ciclos de vida: Transient, Scoped y Singleton";

    public void Run()
    {
        var options = new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true };
        using ServiceProvider provider = new ServiceCollection()
            .AddLifetimeDemo()
            .BuildServiceProvider(options);

        ConsoleWriter.Step("Resolvemos OperationReporter dos veces en cada scope (simula dos peticiones HTTP):");
        ConsoleWriter.Detail($"{"Scope / Resolución",-22}{"Transient",-12}{"Scoped",-12}{"Singleton",-12}");

        for (int scopeNumber = 1; scopeNumber <= 2; scopeNumber++)
        {
            // CreateScope() abre un ámbito; al salir del using, el scope se cierra y libera
            // (Dispose) los servicios Scoped/Transient IDisposable que creó.
            using IServiceScope scope = provider.CreateScope();

            // ¡Importante! Los servicios Scoped se resuelven desde scope.ServiceProvider,
            // NO desde el proveedor raíz.
            _ = scope.ServiceProvider.GetRequiredService<ScopedUnitOfWork>();

            for (int resolution = 1; resolution <= 2; resolution++)
            {
                OperationReporter reporter = scope.ServiceProvider.GetRequiredService<OperationReporter>();
                ConsoleWriter.Detail(
                    $"{$"Scope {scopeNumber} / #{resolution}",-22}{reporter.Transient,-12}{reporter.Scoped,-12}{reporter.Singleton,-12}");
            }
        }

        ConsoleWriter.Success("Transient: siempre distinto. Scoped: igual dentro del scope. Singleton: siempre igual.");

        ShowCaptiveDependencyValidation();
    }

    private static void ShowCaptiveDependencyValidation()
    {
        ConsoleWriter.Step("Dependencia cautiva: un Singleton que depende de un Scoped.");

        IServiceCollection services = new ServiceCollection()
            .AddLifetimeDemo()
            .AddSingleton<CaptiveDependencyCache>(); // ❌ Singleton -> Scoped

        try
        {
            // Con ValidateOnBuild + ValidateScopes el error se detecta AL ARRANCAR la app,
            // no en producción cuando ya se han mezclado datos de distintos usuarios.
            using ServiceProvider provider = services.BuildServiceProvider(
                new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        }
        catch (AggregateException ex)
        {
            ConsoleWriter.Warning(ex.InnerException?.Message ?? ex.Message);
        }

        ConsoleWriter.Success("La validación del contenedor nos protegió del error.");
    }
}
