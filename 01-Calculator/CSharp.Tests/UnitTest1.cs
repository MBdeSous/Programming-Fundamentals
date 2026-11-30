using Xunit;

public class CalculatorTests
{
    [Fact]
    public void TestAddition()
    {
        Assert.Equal(15, Calculator.Add(10, 5));
    }

    [Fact]
    public void TestSubtraction()
    {
        Assert.Equal(5, Calculator.Subtract(10, 5));
    }

    [Fact]
    public void TestMultiplication()
    {
        Assert.Equal(50, Calculator.Multiply(10, 5));
    }

    [Fact]
    public void TestDivision()
    {
        Assert.Equal(2, Calculator.Divide(10, 5));
    }

    [Fact]
    public void TestDivisionByZero()
    {
        Assert.Throws<DivideByZeroException>(
            () => Calculator.Divide(10, 0)
        );
    }

    [Fact]
    public void TestNegativeNumbers()
    {
        Assert.Equal(-5, Calculator.Add(-10, 5));
    }

    [Fact]
    public void TestDecimalNumbers()
    {
        Assert.Equal(0.3, Calculator.Add(0.1, 0.2), 10);
    }
}