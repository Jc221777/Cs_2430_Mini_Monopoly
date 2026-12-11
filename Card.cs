namespace MiniMonopoly;
/**
 * Handles all of the card elements in our simulation
 *
 * Team 03
 * Jasey Christensen, Thaddeus Schlep & Tristan Taj
 * CS 2430, section 002
 * Programming Project 4: Monopoly Simulation
 *
 * @author Thaddeus
 */
public class Card
{
    public enum Type
    {
        /// Payload is the index of the space to advance to
        AdvanceToSquare,
        /// Payload is the Space.Type to advance to
        AdvanceToNearest,
        /// Payload is ignored
        GetOutOfJailFree,
        /// Payload is ignored
        GoToJail,
        /// Payload is the number of spaces to move backwards
        GoBack,
        /// Payload is ignored
        Ignored
    }

    private readonly Type _type;
    private readonly uint _payload;

    public Card(Card card)
    {
        _type = card._type;
        _payload = card._payload;
    }
    
    public Card(Type type, uint payload)
    {
        _type = type;
        _payload = payload;
    }

    /**
     * Performs the action related to this card on the given player.
     */
    public void Handle(Player player)
    {
        switch (_type)
        {
            case Type.AdvanceToSquare:
                player.Square = _payload;
                break;
            case Type.AdvanceToNearest:
                // Search board for next square after the player that matches the payload
                for (uint i = player.Square + 1; i != player.Square; i = (uint)(++i % Space.Board.Length))
                {
                    if ((uint)Space.Board[i].SpaceType != _payload)
                        continue;

                    player.Square = i;
                    break;
                }
                break;
            case Type.GetOutOfJailFree:
                player.InJail = false;
                --player.OutOfJailCardCount;
                break;
            case Type.GoToJail:
                player.InJail = true;
                player.Square = 10;
                break;
            case Type.GoBack:
                player.Square -= _payload;
                break;
            case Type.Ignored: break;
            default: throw new ArgumentOutOfRangeException();
        }
    }
}