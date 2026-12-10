namespace MiniMonopoly;

public static class Simulation
{
    private class Context(bool usesStrategyA, int turnCount)
    {
        private readonly Deck _communityChest = new(Deck.CommunityCards);
        private readonly Deck _chance = new(Deck.ChanceCards);

        public readonly Space[] Board = [.. Space.Board.Select(item => new Space(item.SpaceType))];
        
        private readonly Player _player = new(usesStrategyA);

        public void Run()
        {
            // Run the simulation
            uint i = 0;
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
                switch (Board[_player.Square].SpaceType)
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
                ++Board[_player.Square].LandingCount;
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
        for (uint i = 0; i < contexts.Length; ++i)
        {
            Context context = contexts[i] = new Context(i < simulationsPerStrategy, turnCounts[i % turnCounts.Length]);
            threads[i] = new Thread(context.Run);
            threads[i].Start();
        }

        // Wait for, collect, and write simulation results
        uint[] totalLandingsA = new uint[Space.Board.Length];
        uint[] totalLandingsB = new uint[Space.Board.Length];
        uint[] landingsForMillionRunsA = new uint[Space.Board.Length];
        uint[] landingsForMillionRunsB = new uint[Space.Board.Length];
        for (uint i = 0; i < contexts.Length; ++i)
        {
            threads[i].Join();
            
            if (i < simulationsPerStrategy)  // using strategy A
                for (uint j = 0; j < contexts[i].Board.Length; ++j)
                    totalLandingsA[j] += contexts[i].Board[j].LandingCount;
            else
                for (uint j = 0; j < contexts[i].Board.Length; ++j)
                    totalLandingsB[j] += contexts[i].Board[j].LandingCount;

            if (i % turnCounts.Length != 3) continue;  // skip if not a million run

            if (i < simulationsPerStrategy)  // using strategy A
                for (uint j = 0; j < contexts[i].Board.Length; ++j)
                    landingsForMillionRunsA[j] += contexts[i].Board[j].LandingCount;
            else
                for (uint j = 0; j < contexts[i].Board.Length; ++j)
                    landingsForMillionRunsB[j] += contexts[i].Board[j].LandingCount;
        }
        FileStream stream = new FileStream("../../results.csv", FileMode.Create);
        StreamWriter writer = new StreamWriter(stream);
        writer.Write("A,B\n");
        for (uint i = 0; i < landingsForMillionRunsA.Length; ++i)
            writer.Write($"{landingsForMillionRunsA[i] / 10000.0},{landingsForMillionRunsB[i] / 10000.0}\n");
        writer.Close();
        stream.Close();
        
        // Analyze simulation results
        const uint maxHighestLandingCounts = 5;
        uint[] highestLandingCountsA = new uint[maxHighestLandingCounts];
        uint[] highestLandingCountsB = new uint[maxHighestLandingCounts];
        for (uint i = 0; i < Space.Board.Length; ++i)
        {
            for (uint j = 0; j < maxHighestLandingCounts; ++j)
            {
                if (totalLandingsA[highestLandingCountsA[j]] > totalLandingsA[i])
                {
                    highestLandingCountsA[j] = i;
                    break;
                }
            }
            for (uint j = 0; j < maxHighestLandingCounts; ++j)
            {
                if (totalLandingsB[highestLandingCountsB[j]] > totalLandingsB[i])
                {
                    highestLandingCountsB[j] = i;
                    break;
                }
            }
        }
        
        // Analyze simulation results
        Console.WriteLine("A: [{0}]", string.Join(", ", highestLandingCountsA));
        Console.WriteLine("B: [{0}]", string.Join(", ", highestLandingCountsB));
    }
}