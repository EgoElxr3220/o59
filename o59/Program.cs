internal class Program
{
    private static void Main(string[] args)
    {
        GameRules gameRules = new GameRules();
        gameRules.DisplayGameRules();
    }
}

public class GameRules
{
    public const int MAX_LEVEL = 50;
    public const int STARTING_HEALTH = 100;
    public const int MAX_INVENTORY = 20;

    public void DisplayGameRules()
    {
        Console.WriteLine("Game Rules");
        Console.WriteLine($"Max Level: {MAX_LEVEL}");
        Console.WriteLine($"Starting Health: {STARTING_HEALTH}");
        Console.WriteLine($"Max Inventory Size: {MAX_INVENTORY}");
    }
}
