namespace SlotsBasic;

public static class SlotConsole
{
    private const int AnimationFrames = 12;
    private const int FrameDelayMilliseconds = 100;

    public static void DisplaySpin(SpinResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        Console.WriteLine("Bet: $1");

        if (Console.IsOutputRedirected)
        {
            DisplayFinalResult(result);
            return;
        }

        var symbols = SlotGame.Paytable;
        for (var frame = 0; frame < AnimationFrames; frame++)
        {
            var first = symbols[frame % symbols.Count];
            var second = symbols[(frame + 1) % symbols.Count];
            var third = symbols[(frame + 2) % symbols.Count];

            Console.Write($"\r{FormatReels(first.Name, second.Name, third.Name)}");
            Thread.Sleep(FrameDelayMilliseconds);
        }

        Console.WriteLine();
        DisplayFinalResult(result);
    }

    private static void DisplayFinalResult(SpinResult result)
    {
        Console.WriteLine($"Final: {FormatReels(result.First.Name, result.Second.Name, result.Third.Name)}");
        Console.WriteLine($"Payout: ${result.Payout:0.##}");
    }

    private static string FormatReels(string first, string second, string third)
    {
        return $"| {first,-6} | {second,-6} | {third,-6} |";
    }
}