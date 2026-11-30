namespace MiniMonopoly;

public class Player
{
    internal uint square;
    internal bool inJail;
    internal uint outOfJailCardCount;

    public void TakeTurn()
    {
        // Roll two dice :)
        uint dice0 = (uint)Random.Shared.NextInteger(0, 36);
        uint dice1 = dice0 % 6 + 1;
        dice0 = dice0 / 6 + 1;
        
        square = (uint)(square + dice0 + dice1 % Space.Board.Length);

        ++Space.Board[square].count;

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
                
                break;
            default: throw new ArgumentOutOfRangeException();
        }

        // Act based on square
        // Update square count
        
        return;
    }
}