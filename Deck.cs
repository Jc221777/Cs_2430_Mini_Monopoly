namespace MiniMonopoly;
/**
 * Simulates the deck elements of monopoly including both chance decks and community decks
 * as well as discard pile and shuffling
 *
 * Team 03
 * Jasey Christensen, Thaddeus Schlep & Tristan Taj
 * CS 2430, section 002
 * Programming Project 4: Monopoly Simulation
 *
 * @author Jasey
 */
public class Deck
{
    public static readonly Card[] ChanceCards =
    [
        new (Card.Type.AdvanceToSquare, 39),
        new (Card.Type.AdvanceToSquare, 0),
        new (Card.Type.AdvanceToSquare, 24),
        new (Card.Type.AdvanceToSquare, 11),
        new (Card.Type.AdvanceToNearest, (uint)Space.Type.Railroad),
        new (Card.Type.AdvanceToNearest, (uint)Space.Type.Railroad),
        new (Card.Type.AdvanceToNearest, (uint)Space.Type.Utility),
        new (Card.Type.Ignored, 0),
        new (Card.Type.GetOutOfJailFree, 0),
        new (Card.Type.GoBack, 3),
        new (Card.Type.GoToJail, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0)
    ];

    public static readonly Card[] CommunityCards =
    [
        new (Card.Type.AdvanceToSquare, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.GetOutOfJailFree, 0),
        new (Card.Type.GoToJail, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
        new (Card.Type.Ignored, 0),
    ];

    private readonly Card[] _cards;
    private Card[] _drawPile;
    private uint _drawPileSize;

    public Deck(Card[] cards)
    {
        _cards = cards;
        _drawPile = [.. _cards.Select(a => new Card(a)).Shuffle()];
    }

    public Card Draw()
    {
        if (_drawPileSize == 0)
        {
            _drawPile = [.. _cards.Select(a => new Card(a)).Shuffle()];
            _drawPileSize = (uint)_cards.Length;
        }
        return new Card(_drawPile[--_drawPileSize]);
    }
}