using DependencyInjection.Examples.Common;
using Microsoft.Extensions.DependencyInjection;

namespace DependencyInjection.Examples.Examples.E09KeyedServices;

/// <summary>Demuestra los servicios con clave de .NET 8.</summary>
public sealed class KeyedServicesExample : IExample
{
    public int Number => 9;

    public string Title => "Servicios con clave (Keyed Services, .NET 8+)";

    public void Run()
    {
        var services = new ServiceCollection();

        // Registramos dos implementaciones de la misma interfaz, cada una con su clave.
        services.AddKeyedTransient<INotificationSender, EmailNotificationSender>(NotificationChannels.Email);
        services.AddKeyedTransient<INotificationSender, SmsNotificationSender>(NotificationChannels.Sms);
        services.AddTransient<UrgentAlertService>();

        using ServiceProvider provider = services.BuildServiceProvider(
            new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        ConsoleWriter.Step("UrgentAlertService pide la clave \"sms\" con [FromKeyedServices]:");
        UrgentAlertService alertService = provider.GetRequiredService<UrgentAlertService>();
        ConsoleWriter.Detail($"Canal inyectado: {alertService.Channel}");
        alertService.SendAlert(SampleData.Customer, "Detectamos un inicio de sesión inusual.");

        ConsoleWriter.Step("También se puede resolver por clave directamente (útil en infraestructura):");
        INotificationSender email = provider.GetRequiredKeyedService<INotificationSender>(NotificationChannels.Email);
        email.Send(SampleData.Customer, "Resumen semanal de tus pedidos.");

        ConsoleWriter.Success("Elegimos la implementación por nombre sin acoplarnos a la clase concreta.");
    }
}
