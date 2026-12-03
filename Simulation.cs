namespace MiniMonopoly;

public class Simulation
{
    public static void Main()
    {
        // Simulate
        Player[] players = new Player[10 * 2 * 4];
        int[] turnCounts = [1000, 10000, 100000, 1000000];
        
        for (int i = 0; i < players.Length; ++i)
            players[i] = new Player();
        
        for (int i = 0; i < players.Length / 2; ++i)
            players[i].usingStrategyA = true;
        
        for(int i = 0; i < players.Length; ++i) {
            int turnCount = turnCounts[i % turnCounts.Length];
            while (--turnCount > 0)
                players[i].TakeTurn();
        }
    }
}