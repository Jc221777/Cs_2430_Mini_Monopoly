# Programming Project 4: Capstone – Monopoly Simulation

**Team Name:** Team 03  
**Course:** CS 2430  
**Semester:** Fall 2026

**Team Members:**
- Jasey Christensen
- Thaddeus Schlep
- Tristan Taj

---

## 1. Introduction – Tristan

In the game of Monopoly movement is largely determined by random dice rolls, but not all squares have a equal probability of being landed on. Things like Chance and Community Chest cards as well as consecutive doubles, and jail rules all end up influencing what squares end up getting more frequently visited. In this project we simulate movement along a 40 square monopoly board using two different jail strategies to generate data and determine how they differ on their landing probabilities.

Simulation ends up being suitable for this problem because of how much random factors create complexity in predicting outcomes. Being able to simulate increasingly larger amounts of turns under two different strategies allows for empirical patterns to be found in how theses strategies may meaningfully impact the landing probability of each square in the game.

## 2. Methods / Implementation – Thaddeus

- Describe how the board, decks, and player state were represented.
- Describe both jail strategies and where they differ in the code.
- Explain how deck behavior (shuffle, discard, and reshuffle) matches the chosen interpretation of the rules.
- Mention the programming language, tools, and any libraries used.

## 3. Results – Jasey

- Show sample tables for at least one run of Strategy A and one run of Strategy B.
- Highlight the most frequently landed-on squares for large *n* (100,000 and 1,000,000).
- Note whether the runs appeared to converge and how this was determined.
- Summarize the results of the 20 simulations and reference the supporting datasets.

## 4. Discussion / Analysis – Tristan

- **Convergence for Strategy A:** How did the percentages for each square change between runs for *n* = 1,000, 10,000, 100,000, and 1,000,000? Did the results stabilize?
- **Stable value of n for Strategy A:** Was there a value of *n* after which the distribution was nearly the same between runs? How was this determined?
- **Strategy A and B comparison:** At *n* = 1,000,000, were the results noticeably different? Which squares showed the largest differences?
- **Jail effect:** Did the choice of jail strategy noticeably affect the landing probabilities of squares near Jail or squares frequently jumped to by cards (e.g., Illinois Avenue, St. Charles Place, and Boardwalk)? Explain.
- **Multiple players:** Would the answers to the first three questions change if multiple players were simulated? Why or why not?
- Discuss how increasing *n* reduces fluctuation in the context of the Law of Large Numbers.
- Explain any meaningful differences between runs and reference the relevant tables or figures.

## 5. Conclusion – Tristan

- Summarize the main findings.
- Explain what was learned about simulation and empirical probability.

## 6. Summary of Work Done / Lessons Learned – Thaddeus

- Write a short reflective paragraph explaining what worked, what did not, and where the simulation had to be simplified.

## 7. Sources – All Team Members

- Cite any external references used, including Monopoly rules, card lists, and published probability distributions, if applicable.
