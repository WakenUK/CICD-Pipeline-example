using Calc;

namespace Calc.Tests;

// Unit tests: each one checks a single Calculator method in isolation.
public class CalculatorTests
{
    [Fact] public void Add_TwoNumbers() => Assert.Equal(5, Calculator.Add(2, 3));
    [Fact] public void Add_Negatives() => Assert.Equal(-5, Calculator.Add(-2, -3));
    [Fact] public void Subtract_TwoNumbers() => Assert.Equal(6, Calculator.Subtract(10, 4));
    [Fact] public void Multiply_TwoNumbers() => Assert.Equal(42, Calculator.Multiply(6, 7));
    [Fact] public void Multiply_ByZero() => Assert.Equal(0, Calculator.Multiply(123, 0));
    [Fact] public void Divide_TwoNumbers() => Assert.Equal(3, Calculator.Divide(9, 3));
    [Fact] public void Power_TwoToTen() => Assert.Equal(1024, Calculator.Power(2, 10));

    [Fact]
    public void Divide_ByZero_Throws() =>
        Assert.Throws<DivideByZeroException>(() => Calculator.Divide(1, 0));
}
