using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E04MethodInjection;

/// <summary>
/// INYECCIÓN POR MÉTODO (Method Injection / Parameter Injection).
/// <para>
/// La dependencia se pasa como parámetro del método que la usa, no al constructor.
/// </para>
/// <para><b>Úsala cuando</b> la dependencia:</para>
/// <list type="bullet">
///   <item>Cambia en cada llamada (aquí: la política de descuento depende del cliente o la campaña).</item>
///   <item>Solo la necesita UN método de la clase, no toda la clase.</item>
///   <item>La aporta quien llama, porque es él quien conoce el contexto.</item>
/// </list>
/// <para>
/// Esta clase COMBINA dos tipos de inyección, algo muy habitual:
/// la tasa de impuesto es estable durante toda la vida del objeto → <b>constructor</b>;
/// el descuento cambia en cada cobro → <b>método</b>.
/// </para>
/// <para>
/// En ASP.NET Core la verás a menudo: <c>[FromServices]</c> en acciones de controladores,
/// los parámetros de los handlers de Minimal APIs, o el método <c>InvokeAsync</c> de un middleware.
/// </para>
/// </summary>
public sealed class CheckoutCalculator
{
    private readonly decimal _taxRate;

    /// <param name="taxRate">Tasa de impuesto en tanto por uno (por ejemplo 0.18 para el IGV del 18 %).</param>
    public CheckoutCalculator(decimal taxRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(taxRate);
        _taxRate = taxRate;
    }

    /// <summary>Calcula el importe final: aplica el descuento recibido y después el impuesto.</summary>
    /// <param name="order">Pedido a cobrar.</param>
    /// <param name="discountPolicy">Dependencia inyectada SOLO para esta operación.</param>
    public decimal CalculateFinalAmount(Order order, IDiscountPolicy discountPolicy)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(discountPolicy);

        decimal discounted = discountPolicy.Apply(order.Total);
        return decimal.Round(discounted * (1 + _taxRate), 2, MidpointRounding.AwayFromZero);
    }
}
