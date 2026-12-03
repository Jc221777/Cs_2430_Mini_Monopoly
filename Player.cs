namespace MiniMonopoly;

public class Player
{
    internal uint square;
    internal bool inJail;
    internal uint outOfJailCardCount;
    internal bool usingStrategyA;
    private uint doubleAttempts;

    public void TakeTurn()
    {
        // Roll two dice :)
        uint dice0 = (uint)Random.Shared.NextInteger(0, 36);
        uint dice1 = dice0 % 6 + 1;
        dice0 = dice0 / 6 + 1;
        
        // Handle jail
        if (inJail)
        {
            if (outOfJailCardCount > 0) --outOfJailCardCount;
            else if (!usingStrategyA && dice0 != dice1 && ++doubleAttempts < 3) return;
            inJail = false;
            doubleAttempts = 0;
        }
        
        square = (uint)((square + dice0 + dice1) % Space.Board.Length);

        // Act based on space
        switch (Space.Board[square]._type)
        {
            case Space.Type.Property:
            case Space.Type.Utility:
            case Space.Type.Railroad:
            case Space.Type.FreeParking:
            case Space.Type.Jail:
            case Space.Type.Go:
            case Space.Type.Tax: break;
            case Space.Type.CommunityChest:
                Card.communityChest.Draw().Handle(this);
                break;
            case Space.Type.Chance:
                Card.chance.Draw().Handle(this);
                break;
            case Space.Type.GoToJail:
                square = 20;
                inJail = true;
                break;
            default: throw new ArgumentOutOfRangeException();
        }

        // Update square count
        ++Space.Board[square].count;
    }
}