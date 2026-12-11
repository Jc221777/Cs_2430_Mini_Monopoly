namespace MiniMonopoly;
/**
 * Simulates all of the elements of the spaces on the board like types of properties, utilities
 *
 * Team 03
 * Jasey Christensen, Thaddeus Schlep & Tristan Taj
 * CS 2430, section 002
 * Programming Project 4: Monopoly Simulation
 *
 * @author Thaddeus
 */
public class Space(Space.Type spaceType)
{
    public enum Type
    {
        Property,
        CommunityChest,
        Utility,
        Railroad,
        Chance,
        Tax,
        Go,
        Jail,
        GoToJail,
        FreeParking
    }

    public Type SpaceType = spaceType;
    public uint LandingCount;

    public static Space[] Board =
    [
        new (Type.Go),
        new (Type.Property),
        new (Type.CommunityChest),
        new (Type.Property),
        new (Type.Tax),
        new (Type.Railroad),
        new (Type.Property),
        new (Type.Chance),
        new (Type.Property),
        new (Type.Property),
        new (Type.GoToJail),
        new (Type.Property),
        new (Type.Utility),
        new (Type.Property),
        new (Type.Tax),
        new (Type.Railroad),
        new (Type.Property),
        new (Type.Chance),
        new (Type.Property),
        new (Type.Property),
        new (Type.Jail),
        new (Type.Property),
        new (Type.Utility),
        new (Type.Property),
        new (Type.Property),
        new (Type.Railroad),
        new (Type.Property),
        new (Type.CommunityChest),
        new (Type.Property),
        new (Type.Property),
        new (Type.FreeParking),
        new (Type.Property),
        new (Type.Chance),
        new (Type.Property),
        new (Type.Property),
        new (Type.Railroad),
        new (Type.Property),
        new (Type.Property),
        new (Type.Utility),
        new (Type.Property),
    ];
}