namespace PnMaterials.Domain.Services;

/// <summary>
/// Генератор 8-значных кодов материалов (диапазон 10000000–19999999).
/// </summary>
public interface IMaterialCodeGenerator
{
    string GenerateNext();
}

/// <summary>
/// Последовательный генератор кодов материалов, начиная с указанного значения.
/// </summary>
public sealed class SequentialMaterialCodeGenerator : IMaterialCodeGenerator
{
    private long _current;

    private const long MinCode = 10_000_000;
    private const long MaxCode = 19_999_999;

    /// <param name="lastUsedCode">
    /// Последний использованный код (следующий вызов вернёт lastUsedCode + 1).
    /// Если null — нумерация начинается с 10000000.
    /// </param>
    public SequentialMaterialCodeGenerator(long? lastUsedCode = null)
    {
        _current = lastUsedCode ?? (MinCode - 1);
    }

    public string GenerateNext()
    {
        var next = Interlocked.Increment(ref _current);

        if (next > MaxCode)
            throw new InvalidOperationException("Исчерпан диапазон кодов материалов");

        return next.ToString("D8");
    }
}
