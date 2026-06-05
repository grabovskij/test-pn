using PnMaterials.Domain.Services;

namespace PnMaterials.Domain.Tests;

public class RequestNumberGeneratorTests
{
    [Fact]
    public void GenerateNext_ReturnsExactly10Digits()
    {
        var generator = new SequentialRequestNumberGenerator();

        var number = generator.GenerateNext();

        Assert.Equal(10, number.Length);
        Assert.True(number.All(char.IsDigit), $"Number '{number}' contains non-digit characters");
    }

    [Fact]
    public void GenerateNext_FirstNumberIs5000000000()
    {
        var generator = new SequentialRequestNumberGenerator();

        var number = generator.GenerateNext();

        Assert.Equal("5000000000", number);
    }

    [Fact]
    public void GenerateNext_SequentialCallsReturnAscendingValues()
    {
        var generator = new SequentialRequestNumberGenerator();

        var num1 = generator.GenerateNext();
        var num2 = generator.GenerateNext();
        var num3 = generator.GenerateNext();

        Assert.True(long.Parse(num1) < long.Parse(num2));
        Assert.True(long.Parse(num2) < long.Parse(num3));
    }

    [Fact]
    public void GenerateNext_ContinuesFromLastUsedNumber()
    {
        var generator = new SequentialRequestNumberGenerator(lastUsedNumber: 5000000010);

        var number = generator.GenerateNext();

        Assert.Equal("5000000011", number);
    }
}
