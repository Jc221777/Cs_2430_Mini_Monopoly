namespace MiniMonopoly;
/**
 *A data class that handles player attributes like what
 * square they are on and if they are in jail or not
 *
 * Team 03
 * Jasey Christensen, Thaddeus Schlep & Tristan Taj
 * CS 2430, section 002
 * Programming Project 4: Monopoly Simulation
 *
 * @author Thaddeus
 */
public class Player(bool usesStrategyA)
{
    internal uint Square;
    internal bool InJail;
    internal uint OutOfJailCardCount;
    internal readonly bool UsingStrategyA = usesStrategyA;
    internal uint DoubleAttempts;
    internal uint DoublesCount;
}