using NUnit.Framework;

namespace MiniMonopoly.Tests;
/**
 *A test  class for testing the card class
 *
 * Team 03
 * Jasey Christensen, Thaddeus Schlep & Tristan Taj
 * CS 2430, section 002
 * Programming Project 4: Monopoly Simulation
 *
 * @author Jasey
 */
[TestFixture]
public class CardTests
{
    //test to ensure the advance to square card type works as expected
    [Test]
    public void Handle_AdvanceToSquare_SetsPlayerSquareToPayload()
    {
        //create dummy player and start him on square 0
        var player = new Player(true) { Square = 0 };
        //pull advance to square card and have the player go to square 10
        var card = new Card(Card.Type.AdvanceToSquare, 10);
        //player uses card
        card.Handle(player);
        //Checks to make sure the player is in spot 10
        Assert.That(player.Square, Is.EqualTo(10u));
    }
    
    //tests to ensure the advance to nearest card type works as expected to railroad
    [Test]
    public void Handle_AdvanceToNearest_MovesToNextMatchingSpaceType_Railroad()
    {
        // Find the first space on the board at index 1 to use as a target type
        
        //create dummy player and start him on square 0
        var player = new Player (true){Square = 0};
        //pull advance to nearest card and have the nearest space be the value assigned to the target space type
        var card = new Card(Card.Type.AdvanceToNearest, (uint)Space.Type.Railroad);
        //player uses card
        card.Handle(player);
        //Checks to ensure the player landed on the right space number
        Assert.That(player.Square, Is.EqualTo(5u));
        //checks to ensure the player landed on the right space type
        Assert.That(Space.Board[player.Square].SpaceType, Is.EqualTo(Space.Type.Railroad));
    }
    
    //tests to ensure the advance to nearest card type works as expected to utility
    [Test]
    public void Handle_AdvanceToNearest_MovesToNextMatchingSpaceType_Utility()
    {
        // Find the first space on the board at index 1 to use as a target type
        
        //create dummy player and start him on square 0
        var player = new Player (true){Square = 0};
        //pull advance to nearest card and have the nearest space be the value assigned to the target space type
        var card = new Card(Card.Type.AdvanceToNearest, (uint)Space.Type.Utility);
        //player uses card
        card.Handle(player);
        //Checks to ensure the player landed on the right space number
        Assert.That(player.Square, Is.EqualTo(12u));
        //checks to ensure the player landed on the right space type
        Assert.That(Space.Board[player.Square].SpaceType, Is.EqualTo(Space.Type.Utility));
    }
    
    //tests to ensure the advance to nearest card type works as expected around go to nearest railroad
    [Test]
    public void Handle_AdvanceToNearest_MovesToNextMatchingSpaceType_AroundGo_ToRailroad()
    {
        // Find the first space on the board at index 1 to use as a target type
        
        //create dummy player and start him on square 0
        var player = new Player (true){Square = 0};
        //pull advance to nearest card and have the nearest space be the value assigned to the target space type
        var card = new Card(Card.Type.AdvanceToNearest, (uint)Space.Type.Railroad);
        //player uses card
        card.Handle(player);
        //Checks to ensure the player landed on the right space number
        Assert.That(player.Square, Is.EqualTo(5u));
        //checks to ensure the player landed on the right space type
        Assert.That(Space.Board[player.Square].SpaceType, Is.EqualTo(Space.Type.Railroad));
    }

    //test to ensure go to jail card sends player to jail
    [Test]
    public void Ensure_Go_To_Jail_Card_Sends_Player_To_Jail()
    {
        //create dummy player that starts on go and is not in jail
        var player = new Player(true) { Square = 0, InJail = false};
        
        //give player go to jail card
        var card = new Card(Card.Type.GoToJail, 10);
        card.Handle(player);
        
        Assert.That(player.InJail, Is.True);
    }
}
