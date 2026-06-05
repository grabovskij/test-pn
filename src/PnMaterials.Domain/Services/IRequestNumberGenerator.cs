namespace PnMaterials.Domain.Services;

/// <summary>
/// Генератор 10-значных номеров заявок (нумерация с 5000000000).
/// </summary>
public interface IRequestNumberGenerator
{
    string GenerateNext();
}

/// <summary>
/// Последовательный генератор номеров заявок.
/// </summary>
public sealed class SequentialRequestNumberGenerator : IRequestNumberGenerator
{
    private long _current;

    private const long StartNumber = 5_000_000_000;
    private const long MaxNumber = 9_999_999_999;

    /// <param name="lastUsedNumber">
    /// Последний использованный номер (следующий вызов вернёт lastUsedNumber + 1).
    /// Если null — нумерация начинается с 5000000000.
    /// </param>
    public SequentialRequestNumberGenerator(long? lastUsedNumber = null)
    {
        _current = lastUsedNumber ?? (StartNumber - 1);
    }

    public string GenerateNext()
    {
        var next = Interlocked.Increment(ref _current);

        if (next > MaxNumber)
            throw new InvalidOperationException("Исчерпан диапазон номеров заявок");

        return next.ToString("D10");
    }
}
