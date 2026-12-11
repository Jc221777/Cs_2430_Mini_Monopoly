using NUnit.Framework;

namespace MiniMonopoly.Tests;
/**
 *A test  class for testing the Deck class
 *
 * Team 03
 * Jasey Christensen, Thaddeus Schlep & Tristan Taj
 * CS 2430, section 002
 * Programming Project 4: Monopoly Simulation
 *
 * @author Jasey
 */
[TestFixture]
public class DeckTest
{
    //Test to ensure deck shuffles when all cards are picked
    [Test]
    public void Ensure_Deck_Shuffles_When_All_Cards_Are_Picked()
    {
        //create two test decks
        var deck1 = new Deck(Deck.ChanceCards);
        var deck2 = new Deck(Deck.ChanceCards);
        for (var i = 0; i < 16; ++i)
        //draw all cards from one of the decks to force a shuffle
        {
            deck2.Draw();
        }
        // ensure that the newly shuffled deck is not equal to the original
        Assert.That(deck1, Is.Not.EqualTo(deck2));
    }
    
    //Test to ensure duplicate cards cant be selected
    [Test]
    public void Ensure_Cards_Cannot_Be_Picked_Up_More_Than_Once_before_Shuffle()
    {
        //Expected numbers  during turn to verify no duplicate cards where picked
        var expectedSquares = new uint[] { 0, 11, 24, 39, 10 };
       //test deck to control where player moves so we can see that no duplicate moves are made
        var testDeck = new[]
        {
            new Card(Card.Type.AdvanceToSquare, 0),
            new Card(Card.Type.AdvanceToSquare, 11),
            new Card(Card.Type.AdvanceToSquare, 24),
            new Card(Card.Type.AdvanceToSquare, 39),
            new Card(Card.Type.GoToJail, 0)
        };
        
        var deck = new Deck(testDeck);
        
        var resultingSquares = new List<uint>();
        
        for (int i = 0; i < testDeck.Length; i++)
        //dummy player draws all five cards and we store his movement in a list
        {
            var player = new Player (true){ Square = 5 };
            var drawn = deck.Draw();
            drawn.Handle(player);
            resultingSquares.Add(player.Square);
        }
        //ensure that the destinations match the expected ones if so then no dupelicate cards where pulled
        Assert.That(resultingSquares, Is.EquivalentTo(expectedSquares));
    }
}
  

