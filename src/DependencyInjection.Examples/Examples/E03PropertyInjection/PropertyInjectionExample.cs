using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E03PropertyInjection;

/// <summary>Demuestra la inyección por propiedad con un valor por defecto (Null Object).</summary>
public sealed class PropertyInjectionExample : IExample
{
    public int Number => 3;

    public string Title => "Inyección por propiedad (dependencias opcionales)";

    public void Run()
    {
        Order[] orders = [SampleData.Order, SampleData.Order with { Id = 1002, Total = 99.90m }];

        ConsoleWriter.Step("Sin inyectar nada: usa NullAuditLogger, no se audita y no falla:");
        var generator = new SalesReportGenerator();
        ConsoleWriter.Detail(generator.Generate(orders));

        ConsoleWriter.Step("Inyectando un ConsoleAuditLogger a través de la propiedad:");
        var auditedGenerator = new SalesReportGenerator
        {
            AuditLogger = new ConsoleAuditLogger(), // <- aquí ocurre la inyección
        };
        ConsoleWriter.Detail(auditedGenerator.Generate(orders));

        ConsoleWriter.Success("La dependencia es opcional y la clase siempre está en un estado válido.");
    }
}
