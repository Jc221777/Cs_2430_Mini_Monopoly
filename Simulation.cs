namespace MiniMonopoly;

public class Simulation
{
    public static void Main()
    {
        Player player = new Player();

        uint turnCount = 1001;
        while (--turnCount != 0)
            player.TakeTurn();
    }
}