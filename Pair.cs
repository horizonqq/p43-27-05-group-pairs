// ГОТОВЫЙ КЛАСС: два напарника.
// Этот файл НЕ МЕНЯТЬ.

public class Pair
{
    public string First { get; }
    public string Second { get; }

    public Pair(string first, string second)
    {
        First = first;
        Second = second;
    }

    public override string ToString() => $"{First} — {Second}";
}
