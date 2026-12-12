namespace SlotsBasic;

public sealed record SlotSymbol(string Name, decimal Payout);

public sealed record SpinResult(
    SlotSymbol First,
    SlotSymbol Second,
    SlotSymbol Third,
    decimal Payout);

public static class SlotGame
{
    public static IReadOnlyList<SlotSymbol> Paytable { get; } = Array.AsReadOnly(
        new[]
        {
            new SlotSymbol("Cherry", 3m),
            new SlotSymbol("Lemon", 5m),
            new SlotSymbol("Seven", 10m)
        });

    public static SpinResult Spin(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        var first = Paytable[random.Next(Paytable.Count)];
        var second = Paytable[random.Next(Paytable.Count)];
        var third = Paytable[random.Next(Paytable.Count)];

        return new SpinResult(first, second, third, CalculatePayout(first, second, third));
    }

    public static decimal CalculatePayout(SlotSymbol first, SlotSymbol second, SlotSymbol third)
    {
        return first == second && second == third ? first.Payout : 0m;
    }
}