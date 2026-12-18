using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E02ConstructorInjection;

/// <summary>
/// INYECCIÓN POR CONSTRUCTOR (Constructor Injection).
/// <para>
/// Es la forma RECOMENDADA y la más usada en .NET. La clase declara en su constructor
/// todo lo que necesita para funcionar, y quien la crea está OBLIGADO a dárselo.
/// </para>
/// <para><b>Ventajas:</b></para>
/// <list type="bullet">
///   <item>Dependencias explícitas: el constructor es la "lista de requisitos" de la clase.</item>
///   <item>Objeto siempre válido: no puede existir un OrderService sin notificador.</item>
///   <item>Inmutabilidad: el campo es <c>readonly</c>, nadie lo cambia después.</item>
///   <item>Fácil de probar: en un test pasamos un "fake" en lugar del envío real.</item>
/// </list>
/// <para>
/// <b>Úsala para:</b> dependencias OBLIGATORIAS (la gran mayoría).
/// Si un constructor necesita muchos parámetros (más de 4 o 5), suele ser señal de que
/// la clase tiene demasiadas responsabilidades (viola el principio de Responsabilidad Única).
/// </para>
/// </summary>
public sealed class OrderService
{
    // ✅ Dependemos de la ABSTRACCIÓN, no de una clase concreta.
    private readonly INotificationSender _notificationSender;

    /// <summary>Crea el servicio recibiendo (inyectando) el canal de notificación.</summary>
    /// <param name="notificationSender">Implementación que se usará para avisar al cliente.</param>
    /// <exception cref="ArgumentNullException">Si no se proporciona la dependencia.</exception>
    public OrderService(INotificationSender notificationSender)
    {
        // Cláusula de guarda: fallamos rápido si nos inyectan null,
        // en lugar de fallar más tarde con un NullReferenceException difícil de rastrear.
        ArgumentNullException.ThrowIfNull(notificationSender);
        _notificationSender = notificationSender;
    }

    /// <summary>Registra un pedido y notifica al cliente.</summary>
    public void PlaceOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        // ... validar, guardar en base de datos, etc.
        _notificationSender.Send(order.Customer, $"Tu pedido #{order.Id} por {order.Total:C} fue registrado.");
    }
}
