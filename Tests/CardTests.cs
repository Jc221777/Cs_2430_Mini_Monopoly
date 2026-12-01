using NUnit.Framework;

namespace MiniMonopoly.Tests;

[TestFixture]
public class CardTests
{
    //test to ensure the advance to square card type works as expected
    [Test]
    public void Handle_AdvanceToSquare_SetsPlayerSquareToPayload()
    {
        //create dummy player and start him on square 0
        var player = new Player { square = 0 };
        //pull advance to square card and have the player go to square 10
        var card = new Card(Card.Type.AdvanceToSquare, 10);
        //player uses card
        card.Handle(player);
        //Checks to make sure the player is in spot 10
        Assert.That(player.square, Is.EqualTo(10u));
    }
    
    //tests to ensure the advance to nearest card type works as expected
    [Test]
    public void Handle_AdvanceToNearest_MovesToNextMatchingSpaceType()
    {
        // Find the first space on the board at index 1 to use as a target type
        
        //create dummy player and start him on square 0
        var player = new Player { square = 0 };
        //pull advance to nearest card and have the nearest space be the value assigned to the target space type
        var card = new Card(Card.Type.AdvanceToNearest, (uint)Space.Type.Railroad);
        //player uses card
        card.Handle(player);
        //Checks to ensure the player landed on the right space number
        Assert.That(player.square, Is.EqualTo(5u));
        //checks to ensure the player landed on the right space type
        Assert.That(Space.Board[player.square]._type, Is.EqualTo(Space.Type.Railroad));
    }

    
    //tests to ensure the get out of jail free card and card counter work as expected
    [Test]
    public void Handle_GetOutOfJailFree_FreesPlayerAndDecrementsCardCount()
    {
        //create dummy player
        var player = new Player
        {
            //put him in jail
            inJail = true,
            //Give him 1 get out of jail card
            outOfJailCardCount = 1
        };
        //Create new get out of jail card
        var card = new Card(Card.Type.GetOutOfJailFree, 0);
        //have player use the get out of jail card
        card.Handle(player);
        //ensure that the player is out of jail
        Assert.That(player.inJail, Is.False);
        //gets player out of jail and puts him at 0 for now
        Assert.That(player.outOfJailCardCount, Is.EqualTo(0));
    }
    //ensure the go back card works as expected
    [Test]
    public void Handle_GoBack_SubtractsPayloadFromPlayerSquare()
    {
        //create dummy player and start him at square 10
        var player = new Player { square = 10 };
        //give him the go back card and it will move him back 3 spaces
        var card = new Card(Card.Type.GoBack, 3);
        
        //the player uses the card
        card.Handle(player);
        //ensure that the player is at space 7
        Assert.That(player.square, Is.EqualTo(7u));
    }
    //test to ensure the ingore enumeration is implemented correctly
    [Test]
    public void Handle_Ignored_LeavesPlayerStateUnchanged()
    {
        //create dummy player
        var player = new Player
        {
            //put him on square 5
            square = 5,
            //put him in jail
            inJail = true,
            //give him 2 get out of jail cards
            outOfJailCardCount = 2
        };
        //give player the ignored status card
        var card = new Card(Card.Type.Ignored, 99);
        //have player use card
        card.Handle(player);
        //ensure the players status is the exact same after using card
        Assert.That(player.square, Is.EqualTo(5u));
        Assert.That(player.inJail, Is.True);
        Assert.That(player.outOfJailCardCount, Is.EqualTo(2));
    }

   //tests to ensure that if an invalid card is pulled an exception is thrown
    [Test]
    public void Handle_InvalidCardType_ThrowsArgumentOutOfRangeException()
    {
        //create new player
        var player = new Player();
        //give him an invalid card
        var invalidCard = new Card((Card.Type)999, 0);
        //ensure an out of range exception is thrown.
        Assert.Throws<ArgumentOutOfRangeException>(() => invalidCard.Handle(player));
    }
}
