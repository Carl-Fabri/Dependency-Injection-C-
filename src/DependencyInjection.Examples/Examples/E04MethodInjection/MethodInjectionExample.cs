using DependencyInjection.Examples.Common;

namespace DependencyInjection.Examples.Examples.E04MethodInjection;

/// <summary>Demuestra cómo la misma instancia usa una dependencia distinta en cada llamada.</summary>
public sealed class MethodInjectionExample : IExample
{
    public int Number => 4;

    public string Title => "Inyección por método (dependencia distinta en cada llamada)";

    public void Run()
    {
        var calculator = new CheckoutCalculator(taxRate: 0.18m); // Inyección por constructor: IGV 18 %
        IDiscountPolicy[] policies =
        [
            new NoDiscountPolicy(),
            new PercentageDiscountPolicy(10),
            new PercentageDiscountPolicy(25),
        ];

        ConsoleWriter.Step($"Una sola instancia de CheckoutCalculator (IGV 18 %), pedido de {SampleData.Order.Total:C}:");
        foreach (IDiscountPolicy policy in policies)
        {
            decimal finalAmount = calculator.CalculateFinalAmount(SampleData.Order, policy);
            ConsoleWriter.Detail($"{policy.Name,-20} -> {finalAmount:C}");
        }

        ConsoleWriter.Success("La dependencia se decide en el momento de la llamada, no al construir el objeto.");
    }
}
