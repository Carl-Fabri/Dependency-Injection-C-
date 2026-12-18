namespace DependencyInjection.Examples.Common;

/// <summary>Datos de ejemplo compartidos por todas las demostraciones.</summary>
public static class SampleData
{
    public static Customer Customer { get; } = new("Ana Torres", "ana@correo.com", "+51 999 888 777");

    public static Order Order { get; } = new(Id: 1001, Customer: Customer, Total: 250.00m);
}
