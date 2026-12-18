using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E01TightCoupling;

/// <summary>
/// ANTI-EJEMPLO: servicio de pedidos SIN inyección de dependencias.
/// <para>
/// La clase crea ella misma su dependencia con <c>new</c>. Eso provoca ACOPLAMIENTO FUERTE:
/// </para>
/// <list type="number">
///   <item>Solo puede notificar por email. Para usar SMS hay que modificar esta clase
///         (viola el principio Abierto/Cerrado de SOLID).</item>
///   <item>No se puede probar de forma aislada: cada prueba unitaria "enviaría" un correo real.</item>
///   <item>La dependencia está OCULTA: mirando el constructor nadie sabe que esta clase envía correos.</item>
///   <item>La clase decide el ciclo de vida de su dependencia (cuándo se crea y cuándo se libera).</item>
/// </list>
/// <para>El resto de ejemplos muestran cómo resolver cada uno de estos problemas.</para>
/// </summary>
public sealed class TightlyCoupledOrderService
{
    // ❌ Dependencia concreta instanciada dentro de la clase.
    //    "new is glue": el operador new "pega" esta clase a EmailNotificationSender para siempre.
    private readonly EmailNotificationSender _emailSender = new();

    public void PlaceOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        // ... aquí iría la lógica de negocio: validar, guardar en base de datos, etc.
        _emailSender.Send(order.Customer, $"Tu pedido #{order.Id} por {order.Total:C} fue registrado.");
    }
}
