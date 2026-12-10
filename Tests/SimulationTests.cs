using NUnit.Framework;
using NUnit.Framework.Internal;

namespace MiniMonopoly.Tests;
/**
 *A test  class for testing the simulation class
 *
 * Team 03
 * Jasey Christensen, Thaddeus Schlep & Tristan Taj
 * CS 2430, section 002
 * Programming Project 3: Optimal selection
 *
 * @author Jasey
 */
[TestFixture]
public class SimulationTests
{
    private Simulation.Context _context;
    
    [Test] 
    public void TestToEnsurePlayerCanRollDiceToGetOutOfJail()
    {
        //create test instance of the context class
        _context = new Simulation.Context(false, 1, fixedRoll: 7);
        
        //put player in jail
        _context.Player.InJail = true;
        _context.Player.Square = 10;
       
        //run the context class
        _context.Run();
        
        Assert.Multiple(() =>
        {
            Assert.That(_context.Player.InJail, Is.False);
            Assert.That(_context.Player.Square, Is.EqualTo(14));
        });
        
    }
    //to ensure player can successfully leave jail if they fail 3 dice checks
    [Test] 
    public void TestToEnsureDiceRollCanFailAndPlayerCanLeave()
    {
        //create test instance of the context class
        _context = new Simulation.Context(false, 3, fixedRoll: 1);
        
        //put player in jail
        _context.Player.InJail = true;
        _context.Player.Square = 10;
       
        //run the context class
        _context.Run();
        
        Assert.Multiple(() =>
        {
            Assert.That(_context.Player.InJail, Is.False);
            Assert.That(_context.Player.Square, Is.EqualTo(13));
        });
        
    }
    
    //Tests to ensure player successfully uses strategy A to get out of jail
    [Test]
    public void TestToEnsurePlayerUsesStrategyAInJail()
    {
       //instantiate new context with a turn count of two and a dice roll of 3
        _context = new Simulation.Context(true, 2, fixedRoll: 1); 
        
        //put player in jail
        _context.Player.InJail = true;
        _context.Player.Square = 10;
        
        _context.Run();
        
        //assert that player successfully got out of jail and moved in one turn 
        Assert.Multiple(() =>
        {
            Assert.That(_context.Player.InJail, Is.False);
            Assert.That(_context.Player.Square, Is.EqualTo(16));
        });
    }
    
    //test to ensure player goes to jail after rolling 3 doubles
    [Test]
    public void TestToEnsurePlayerGoesToJailAfter3Doubles()
    {
        //create new context with fixed dice rolls of double 1's
        _context = new Simulation.Context(false, 3, fixedRoll: 0);
        
        _context.Run();
        //ensure player is in jail and is on space 10
        Assert.Multiple(() =>
        {
            Assert.That(_context.Player.InJail, Is.True);
            Assert.That(_context.Player.Square, Is.EqualTo(10));
        });
        
        
    }

    //tests to ensure that the player can use a get out of jail free card if they have one
    [Test]
    public void TestsToEnsurePlayerCanUseGetOutOfJailFreeCard()
    {
        _context = new Simulation.Context(false, 1, fixedRoll: 0);   
        
        _context.Player.InJail = true;
        _context.Player.Square = 10;
        _context.Player.OutOfJailCardCount = 1;
        
        _context.Run();
        
        Assert.Multiple(() =>
        {
            Assert.That(_context.Player.OutOfJailCardCount, Is.EqualTo(0));
            Assert.That(_context.Player.InJail, Is.False);
            Assert.That(_context.Player.Square, Is.EqualTo(12));
        });
        
    }

 
}