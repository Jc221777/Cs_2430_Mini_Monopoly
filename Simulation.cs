namespace MiniMonopoly;

public static class Simulation
{
    public class Context(bool usesStrategyA, int turnCount, int? fixedRoll = null)
    {
        private readonly Deck _communityChest = new(Deck.CommunityCards);
        private readonly Deck _chance = new(Deck.ChanceCards);

        private readonly Space[] _board = [.. Space.Board.Select(item => new Space(item.SpaceType))];
        
        public readonly Player player = new(usesStrategyA);

        public uint[] LandingCounts { get; } = new uint[Space.Board.Length];
        public double[] LandingCountProbability { get; } = new double[Space.Board.Length];
        
        public void Run()
        {
            // Run the simulation
            int i = 0;
            while (++i <= turnCount)
            {
                // Roll two dice :)
                uint dice0 = (uint)(fixedRoll ?? Random.Shared.Next(0, 36));
                uint dice1 = dice0 % 6 + 1;
                dice0 = dice0 / 6 + 1;
                
               

                // Handle jail
                if (player.InJail)
                {
                    if (player.OutOfJailCardCount > 0) --player.OutOfJailCardCount;
                    else if (!player.UsingStrategyA && dice0 != dice1 && ++player.DoubleAttempts < 3) continue;
                    player.InJail = false;
                    player.DoubleAttempts = 0;
                }
                else //if player is not in jail
                {
                    if (dice0 == dice1) ++player.DoublesCount; // if rolled a doubles up the doubles count
                    else  player.DoublesCount = 0; //otherwise set the doubles count back to 0

                    if (player.DoublesCount == 3) //if player rolled three doubles send him to jail and end his turn
                    {
                        player.InJail = true;
                        player.Square = 10;
                        ++_board[player.Square].LandingCount;
                        player.DoublesCount = 0;
                        
                        continue;

                    }  
                }
               
        
                player.Square = (uint)((player.Square + dice0 + dice1) % Space.Board.Length);

                // Act based on space
                switch (_board[player.Square].SpaceType)
                {
                    case Space.Type.Property:
                    case Space.Type.Utility:
                    case Space.Type.Railroad:
                    case Space.Type.FreeParking:
                    case Space.Type.Jail:
                    case Space.Type.Go:
                    case Space.Type.Tax: break;
                    case Space.Type.CommunityChest:
                        _communityChest.Draw().Handle(player);
                        break;
                    case Space.Type.Chance:
                        _chance.Draw().Handle(player);
                        break;
                    case Space.Type.GoToJail:
                        player.Square = 10;
                        player.InJail = true;
                        break;
                    default: throw new ArgumentOutOfRangeException();
                }

                // Update square count
                ++_board[player.Square].LandingCount;
            }
            
            // Compile report data
            for (i = 0; i < _board.Length; ++i)
            {
                LandingCounts[i] = _board[i].LandingCount;
                LandingCountProbability[i] = (double)LandingCounts[i] / turnCount;
            }
        }
    }
    
    public static void Main()
    {
        // Simulate
        const uint simulationCount = 10;
        Context[] contexts = new Context[simulationCount * 2 * 4];
        uint simulationsPerStrategy = (uint)contexts.Length / 2;
        Thread[] threads = new Thread[contexts.Length];
        int[] turnCounts = [1000, 10000, 100000, 1000000];
        for (int i = 0; i < contexts.Length; ++i)
        {
            Context context = contexts[i] = new Context(i < simulationsPerStrategy, turnCounts[i % turnCounts.Length]);
            threads[i] = new Thread(context.Run);
            threads[i].Start();
        }

        // Wait for and display simulation results
        for (int i = 0; i < contexts.Length; ++i)
        {
            threads[i].Join();
            Console.WriteLine(
                "{0} # {1} @ [{2}]\n\t[{3}]\n\t[{4}]",
                i < simulationsPerStrategy ? 'A' : 'B',
                i / turnCounts.Length % simulationCount,
                turnCounts[i % turnCounts.Length],
                string.Join(", ", contexts[i].LandingCounts),
                string.Join(", ", contexts[i].LandingCountProbability)
            );
        }
    }
}