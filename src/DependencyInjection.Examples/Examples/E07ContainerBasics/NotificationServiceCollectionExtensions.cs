using DependencyInjection.Examples.Examples.E02ConstructorInjection;
using DependencyInjection.Examples.Examples.E04MethodInjection;
using DependencyInjection.Examples.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DependencyInjection.Examples.Examples.E07ContainerBasics;

/// <summary>
/// BUENA PRÁCTICA: agrupar los registros de un módulo en un método de extensión
/// <c>AddXxx(this IServiceCollection)</c>, igual que hace .NET con <c>AddControllers()</c>,
/// <c>AddDbContext()</c>, <c>AddLogging()</c>... Así el Composition Root (Program.cs) queda limpio
/// y cada módulo es responsable de describir sus propias dependencias.
/// </summary>
public static class NotificationServiceCollectionExtensions
{
    /// <summary>Registra los servicios de notificación y de pedidos.</summary>
    public static IServiceCollection AddOrderNotifications(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // 1) Registro "interfaz -> implementación".
        //    Cuando alguien pida INotificationSender, el contenedor creará un EmailNotificationSender.
        services.AddTransient<INotificationSender, EmailNotificationSender>();

        // 2) Segunda implementación de la MISMA interfaz.
        //    - GetRequiredService<INotificationSender>() devolverá la ÚLTIMA registrada (SMS).
        //    - IEnumerable<INotificationSender> recibirá AMBAS (Email y SMS).
        services.AddTransient<INotificationSender, SmsNotificationSender>();

        // 3) TryAdd*: solo registra si NO existe ya un registro para ese servicio.
        //    Las librerías lo usan para dar valores por defecto sin pisar los del usuario.
        //    Aquí NO tiene efecto porque INotificationSender ya está registrado.
        services.TryAddTransient<INotificationSender, EmailNotificationSender>();

        // 4) Registro mediante FACTORÍA: útil cuando el constructor necesita valores
        //    que el contenedor no sabe resolver (aquí, un decimal de configuración).
        services.AddSingleton<IDiscountPolicy>(_ => new PercentageDiscountPolicy(15));

        // 5) Registro de clases concretas (sin interfaz). El contenedor analiza su constructor
        //    y resuelve automáticamente sus dependencias ("auto-wiring").
        services.AddTransient<OrderService>();
        services.AddTransient<BroadcastNotifier>();

        return services; // Devolver services permite encadenar llamadas (API fluida).
    }
}
