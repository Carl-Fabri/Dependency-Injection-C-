using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Tests;

/// <summary>Datos reutilizables por los tests.</summary>
internal static class TestData
{
    public static Customer Customer { get; } = new("Cliente de Prueba", "test@correo.com", "+51 900 000 000");

    public static Order Order(decimal total = 100m) => new(Id: 42, Customer: Customer, Total: total);
}
