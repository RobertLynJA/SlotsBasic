using Xunit;

namespace SlotsBasic.Tests;

public class SlotGameTests
{
    [Theory]
    [InlineData("Cherry", 3)]
    [InlineData("Lemon", 5)]
    [InlineData("Seven", 10)]
    public void CalculatePayout_ReturnsPayoutForThreeMatchingSymbols(string symbolName, decimal expectedPayout)
    {
        var symbol = SlotGame.Paytable.Single(item => item.Name == symbolName);

        var payout = SlotGame.CalculatePayout(symbol, symbol, symbol);

        Assert.Equal(expectedPayout, payout);
    }

    [Theory]
    [InlineData("Cherry", "Lemon", "Seven")]
    [InlineData("Cherry", "Cherry", "Lemon")]
    [InlineData("Cherry", "Lemon", "Cherry")]
    [InlineData("Lemon", "Cherry", "Cherry")]
    [InlineData("Lemon", "Seven", "Seven")]
    [InlineData("Seven", "Lemon", "Seven")]
    [InlineData("Seven", "Seven", "Lemon")]
    public void CalculatePayout_ReturnsZeroWhenNotAllSymbolsMatch(
        string firstName,
        string secondName,
        string thirdName)
    {
        var first = GetSymbol(firstName);
        var second = GetSymbol(secondName);
        var third = GetSymbol(thirdName);

        var payout = SlotGame.CalculatePayout(first, second, third);

        Assert.Equal(0m, payout);
    }

    [Fact]
    public void Spin_SelectsEachReelFromItsOwnRandomDraw()
    {
        var random = new SequenceRandom(2, 0, 1);

        var result = SlotGame.Spin(random);

        Assert.Equal("Seven", result.First.Name);
        Assert.Equal("Cherry", result.Second.Name);
        Assert.Equal("Lemon", result.Third.Name);
        Assert.Equal(0m, result.Payout);
        Assert.Equal(3, random.Calls);
    }

    private static SlotSymbol GetSymbol(string name)
    {
        return SlotGame.Paytable.Single(symbol => symbol.Name == name);
    }

    private sealed class SequenceRandom : Random
    {
        private readonly int[] _values;
        private int _index;

        public SequenceRandom(params int[] values)
        {
            _values = values;
        }

        public int Calls { get; private set; }

        public override int Next(int maxValue)
        {
            Calls++;

            if (_index >= _values.Length || _values[_index] >= maxValue)
            {
                throw new InvalidOperationException("No valid random value is available.");
            }

            return _values[_index++];
        }
    }
}