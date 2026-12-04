# MiniMonopoly UML Class Diagram (WIP)

```mermaid
classDiagram
    class Simulation {
        <<static>>
        +Main() void$
    }

    class Context {
        -Deck _communityChest
        -Deck _chance
        -Space[] _board
        -Player _player
        -int _turnCount
        +Context(bool usesStrategyA, int turnCount)
        +Run() void
    }

    class Player {
        ~uint Square
        ~bool InJail
        ~uint OutOfJailCardCount
        ~bool UsingStrategyA
        ~uint DoubleAttempts
        +Player(bool usesStrategyA)
    }

    class Space {
        +SpaceType SpaceType
        +uint LandingCount
        +Space[] Board$
        +Space(SpaceType spaceType)
    }

    class Deck {
        +Card[] ChanceCards$
        +Card[] CommunityCards$
        -Card[] _cards
        -Card[] _drawPile
        -uint _drawPileSize
        +Deck(Card[] cards)
        +Draw() Card
    }

    class Card {
        -CardType _type
        -uint _payload
        +Card(Card card)
        +Card(CardType type, uint payload)
        +Handle(Player player) void
    }

    class SpaceType {
        <<enumeration>>
        Property
        CommunityChest
        Utility
        Railroad
        Chance
        Tax
        Go
        Jail
        GoToJail
        FreeParking
    }

    class CardType {
        <<enumeration>>
        AdvanceToSquare
        AdvanceToNearest
        GetOutOfJailFree
        GoToJail
        GoBack
        Ignored
    }

    Simulation ..> Context : creates
    Context "1" *-- "1" Player
    Context "1" *-- "2" Deck
    Context "1" *-- "40" Space : board
    Deck --> "0..*" Card : source cards
    Deck *-- "0..*" Card : draw pile copies
    Card ..> Player
    Card ..> Space
    Card --> CardType
    Space --> SpaceType
```


Notes:

Context is nested within simulation