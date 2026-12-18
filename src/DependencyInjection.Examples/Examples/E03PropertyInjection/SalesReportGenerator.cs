using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E03PropertyInjection;

/// <summary>
/// INYECCIÓN POR PROPIEDAD (Property / Setter Injection).
/// <para>
/// La dependencia se expone como una propiedad pública con <c>set</c>, y quien crea el
/// objeto PUEDE (no está obligado a) asignarle una implementación después de construirlo.
/// </para>
/// <para><b>Úsala solo para dependencias OPCIONALES</b> que tengan un buen valor por defecto.</para>
/// <para><b>Desventajas</b> (por eso no es la opción por defecto):</para>
/// <list type="bullet">
///   <item>Dependencia menos visible: no aparece en el constructor.</item>
///   <item>Se puede cambiar en cualquier momento, incluso a mitad de uso (Temporal Coupling).</item>
///   <item>Si no hay valor por defecto, hay riesgo de NullReferenceException.</item>
///   <item>El contenedor de Microsoft (Microsoft.Extensions.DependencyInjection) NO la soporta de forma
///         automática; contenedores como Autofac sí (con <c>PropertiesAutowired()</c>).</item>
/// </list>
/// </summary>
public sealed class SalesReportGenerator
{
    private IAuditLogger _auditLogger = NullAuditLogger.Instance;

    /// <summary>
    /// Dependencia opcional. Por defecto es un <see cref="NullAuditLogger"/> (no hace nada),
    /// así la clase funciona aunque nadie inyecte nada.
    /// </summary>
    public IAuditLogger AuditLogger
    {
        get => _auditLogger;

        // Nunca aceptamos null: preservamos el invariante "siempre hay un logger válido".
        set => _auditLogger = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>Genera un resumen de ventas de los pedidos indicados.</summary>
    public string Generate(IReadOnlyCollection<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        decimal total = orders.Sum(order => order.Total);
        string report = $"Pedidos: {orders.Count} | Total vendido: {total:C}";

        AuditLogger.Log($"Reporte generado ({orders.Count} pedidos).");
        return report;
    }
}
