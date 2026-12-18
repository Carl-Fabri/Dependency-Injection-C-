using DependencyInjection.Examples.Examples.E04MethodInjection;

namespace DependencyInjection.Examples.Tests;

public sealed class MethodInjectionTests
{
    private readonly CheckoutCalculator _calculator = new(taxRate: 0.18m);

    [Fact]
    public void CalculateFinalAmount_WithoutDiscount_AddsTax()
    {
        decimal result = _calculator.CalculateFinalAmount(TestData.Order(100m), new NoDiscountPolicy());

        Assert.Equal(118.00m, result);
    }

    [Fact]
    public void CalculateFinalAmount_SameInstance_UsesPolicyInjectedOnEachCall()
    {
        decimal withTen = _calculator.CalculateFinalAmount(TestData.Order(100m), new PercentageDiscountPolicy(10));
        decimal withFifty = _calculator.CalculateFinalAmount(TestData.Order(100m), new PercentageDiscountPolicy(50));

        Assert.Equal(106.20m, withTen);
        Assert.Equal(59.00m, withFifty);
    }

    [Fact]
    public void CalculateFinalAmount_WithNullPolicy_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _calculator.CalculateFinalAmount(TestData.Order(), null!));
    }
}
