using PnMaterials.Domain.Services;

namespace PnMaterials.Domain.Tests;

public class MaterialCodeGeneratorTests
{
    [Fact]
    public void GenerateNext_ReturnsExactly8Digits()
    {
        var generator = new SequentialMaterialCodeGenerator();

        var code = generator.GenerateNext();

        Assert.Equal(8, code.Length);
        Assert.True(code.All(char.IsDigit), $"Code '{code}' contains non-digit characters");
    }

    [Fact]
    public void GenerateNext_FirstCharIsOne()
    {
        var generator = new SequentialMaterialCodeGenerator();

        var code = generator.GenerateNext();

        Assert.Equal('1', code[0]);
    }

    [Fact]
    public void GenerateNext_SequentialCallsReturnAscendingValues()
    {
        var generator = new SequentialMaterialCodeGenerator();

        var code1 = generator.GenerateNext();
        var code2 = generator.GenerateNext();
        var code3 = generator.GenerateNext();

        Assert.True(long.Parse(code1) < long.Parse(code2));
        Assert.True(long.Parse(code2) < long.Parse(code3));
    }

    [Fact]
    public void GenerateNext_FirstCodeIs10000000()
    {
        var generator = new SequentialMaterialCodeGenerator();

        var code = generator.GenerateNext();

        Assert.Equal("10000000", code);
    }

    [Fact]
    public void GenerateNext_ContinuesFromLastUsedCode()
    {
        var generator = new SequentialMaterialCodeGenerator(lastUsedCode: 10000005);

        var code = generator.GenerateNext();

        Assert.Equal("10000006", code);
    }
}
