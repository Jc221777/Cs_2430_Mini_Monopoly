namespace MiniMonopoly;

public static class Simulation
{
    private class Context(bool usesStrategyA, int turnCount)
    {
        private readonly Deck _communityChest = new(Deck.CommunityCards);
        private readonly Deck _chance = new(Deck.ChanceCards);

        private readonly Space[] _board = [.. Space.Board.Select(item => new Space(item.SpaceType))];
        
        private readonly Player _player = new (usesStrategyA);
        private int _turnCount = turnCount;

        public void Run()
        {
            // Run the simulation
            while (--_turnCount > 0)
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
        }
    }
    
    public static void Main()
    {
        // Simulate
        Context[] contexts = new Context[10 * 2 * 4];
        Thread[] threads = new Thread[contexts.Length];
        int[] turnCounts = [1000, 10000, 100000, 1000000];
        for (int i = 0; i < contexts.Length; ++i)
        {
            Context context = contexts[i] = new Context(i % 2 == 0, turnCounts[i % turnCounts.Length]);
            threads[i] = new Thread(context.Run);
            threads[i].Start();
        }
        
        foreach (Thread thread in threads)
            thread.Join();
    }
}