namespace MiniMonopoly;

public static class Simulation
{
    private class Context(bool usesStrategyA, int turnCount)
    {
        private readonly Deck _communityChest = new(Deck.CommunityCards);
        private readonly Deck _chance = new(Deck.ChanceCards);

        private readonly Space[] _board = [.. Space.Board.Select(item => new Space(item.SpaceType))];
        
        private readonly Player _player = new(usesStrategyA);

        public uint[] LandingCounts { get; } = new uint[Space.Board.Length];
        public double[] LandingCountProbability { get; } = new double[Space.Board.Length];
        
        public void Run()
        {
            // Run the simulation
            int i = 0;
            while (++i <= turnCount)
            {
                // Roll two dice :)
                uint dice0 = (uint)Random.Shared.NextInteger(0, 36);
                uint dice1 = dice0 % 6 + 1;
                dice0 = dice0 / 6 + 1;
        
                // Handle jail
                if (_player.InJail)
                {
                    if (_player.OutOfJailCardCount > 0) --_player.OutOfJailCardCount;
                    else if (!_player.UsingStrategyA && dice0 != dice1 && ++_player.DoubleAttempts < 3) continue;
                    _player.InJail = false;
                    _player.DoubleAttempts = 0;
                }
        
                _player.Square = (uint)((_player.Square + dice0 + dice1) % Space.Board.Length);

                // Act based on space
                switch (_board[_player.Square].SpaceType)
                {
                    case Space.Type.Property:
                    case Space.Type.Utility:
                    case Space.Type.Railroad:
                    case Space.Type.FreeParking:
                    case Space.Type.Jail:
                    case Space.Type.Go:
                    case Space.Type.Tax: break;
                    case Space.Type.CommunityChest:
                        _communityChest.Draw().Handle(_player);
                        break;
                    case Space.Type.Chance:
                        _chance.Draw().Handle(_player);
                        break;
                    case Space.Type.GoToJail:
                        _player.Square = 10;
                        _player.InJail = true;
                        break;
                    default: throw new ArgumentOutOfRangeException();
                }

                // Update square count
                ++_board[_player.Square].LandingCount;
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