namespace DependencyInjection.Examples.Examples.E04MethodInjection;

/// <summary>
/// Política de descuento (patrón Strategy). Cambia según el contexto de CADA llamada
/// (tipo de cliente, campaña, fecha...), por eso se inyecta por método.
/// </summary>
public interface IDiscountPolicy
{
    string Name { get; }

    decimal Apply(decimal amount);
}

/// <summary>Sin descuento.</summary>
public sealed class NoDiscountPolicy : IDiscountPolicy
{
    public string Name => "Sin descuento";

    public decimal Apply(decimal amount) => amount;
}

/// <summary>Descuento porcentual configurable.</summary>
public sealed class PercentageDiscountPolicy : IDiscountPolicy
{
    private readonly decimal _percentage;

    public PercentageDiscountPolicy(decimal percentage)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(percentage);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(percentage, 100m);
        _percentage = percentage;
    }

    public string Name => $"{_percentage}% de descuento";

    public decimal Apply(decimal amount) => amount - (amount * _percentage / 100m);
}
