namespace MiniMonopoly;

public class Player(bool usesStrategyA)
{
    internal uint Square;
    internal bool InJail;
    internal uint OutOfJailCardCount;
    internal readonly bool UsingStrategyA = usesStrategyA;
    internal uint DoubleAttempts;
    internal uint DoublesCount;
}