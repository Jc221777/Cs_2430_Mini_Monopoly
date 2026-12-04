# MiniMonopoly Design Notes

### Overview

The progam simulates a miniture version of monopoly that tracks how often player lands of each space of the board. It compares two different jail strategies.

### Structure
* Simulation class is the entry point of the program.
* Context is nested within simulation
* A Player class stores things like position, jail status, which strategy is being used and other data.
* A Space class represents game board squares and tracks how many times each has been landed on.
* A Deck class manages chance and community cards.
* A Card class handles a card and its function if applicable.

### Design Decisions
* A array is used for the board because the spaces is predefined (exactly 40)
* Spaces store their landing count to make for simple data collection
* Enumeration is used for space types and cards to easily handle different behavior.
* Chance and Community cards both use Deck class to simplify code.
* Boolean for jail strategies because there is only two.
  
 
