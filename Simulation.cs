namespace MiniMonopoly;
/**
 * Runs the simulations of our monopoly board as well as handles dice rolls and the
 * elements of jail
 *
 * Team 03
 * Jasey Christensen, Thaddeus Schlep & Tristan Taj
 * CS 2430, section 002
 * Programming Project 3: Optimal selection
 *
 * @author Thaddeus
 */
public static class Simulation
{
    public class Context(bool usesStrategyA, int turnCount, int? fixedRoll = null)
    {
        private readonly Deck _communityChest = new(Deck.CommunityCards);
        private readonly Deck _chance = new(Deck.ChanceCards);

        public readonly Space[] Board = [.. Space.Board.Select(item => new Space(item.SpaceType))];
        
        public readonly Player Player = new(usesStrategyA);

        public void Run()
        {
            // Run the simulation
            uint i = 0;
            while (++i <= turnCount)
            {
                // Roll two dice :)
                uint dice0 = (uint)(fixedRoll ?? Random.Shared.Next(0, 36));
                uint dice1 = dice0 % 6 + 1;
                dice0 = dice0 / 6 + 1;
        
                // Handle jail
                if (Player.InJail)
                {
                    if (Player.OutOfJailCardCount > 0) --Player.OutOfJailCardCount;
                    else if (!Player.UsingStrategyA && dice0 != dice1 && ++Player.DoubleAttempts < 3) continue;
                    Player.InJail = false;
                    Player.DoubleAttempts = 0;
                }
                else //if player is not in jail
                {
                    if (dice0 == dice1) ++Player.DoublesCount; // if rolled a doubles up the doubles count
                    else  Player.DoublesCount = 0; //otherwise set the doubles count back to 0

                    if (Player.DoublesCount == 3) //if player rolled three doubles send him to jail and end his turn
                    {
                        Player.InJail = true;
                        Player.Square = 10;
                        ++Board[Player.Square].LandingCount;
                        Player.DoublesCount = 0;
                        
                        continue;
                    }
                }
        
                Player.Square = (uint)((Player.Square + dice0 + dice1) % Space.Board.Length);

                // Act based on space
                switch (Board[Player.Square].SpaceType)
                {
                    case Space.Type.Property:
                    case Space.Type.Utility:
                    case Space.Type.Railroad:
                    case Space.Type.FreeParking:
                    case Space.Type.Jail:
                    case Space.Type.Go:
                    case Space.Type.Tax: break;
                    case Space.Type.CommunityChest:
                        _communityChest.Draw().Handle(Player);
                        break;
                    case Space.Type.Chance:
                        _chance.Draw().Handle(Player);
                        break;
                    case Space.Type.GoToJail:
                        Player.Square = 10;
                        Player.InJail = true;
                        break;
                    default: throw new ArgumentOutOfRangeException();
                }

                // Update square count
                ++Board[Player.Square].LandingCount;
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