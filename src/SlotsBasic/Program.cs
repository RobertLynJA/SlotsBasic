namespace SlotsBasic;

class Program
{
    static void Main(string[] args)
    {
        var result = SlotGame.Spin(Random.Shared);
        SlotConsole.DisplaySpin(result);
    }
}