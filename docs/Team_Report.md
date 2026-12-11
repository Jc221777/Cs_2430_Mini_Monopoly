# Programming Project 4: Capstone – Monopoly Simulation

**Team Name:** Team 03  
**Course:** CS 2430  
**Semester:** Fall 2026

**Team Members:**
- Jasey Christensen
- Thaddeus Schlep
- Tristan Taj

---

## 1. Introduction

In the game of Monopoly movement is largely determined by random dice rolls, but not all squares have an equal probability of being landed on. Things like Chance and Community Chest cards as well as consecutive doubles, and jail rules all end up influencing what squares get more frequently visited. In this project we simulate movement along a 40 square monopoly board using two different jail strategies to generate data and determine how they differ on their landing probabilities.

Simulation ends up being suitable for this problem because of how much random factors create complexity in predicting outcomes. Being able to simulate increasingly larger amounts of turns under two different strategies allows for empirical patterns to be found in how theses strategies may meaningfully impact the landing probability of each square in the game.

## 2. Methods / Implementation – Thaddeus

We chose to use C# for the simulation code because we wanted to branch out from just using Java without taking on learning an entirely different language from scratch. LINQ was the only library used.

The C# simulation program is accompanied by a Python script which creates a chart of the landing probabilities based on the CSV data outputted by the simulation program. `matplotlib` was used to create the chart, and the builtin `csv` module was used to read the CSV data.

### Game Representation

The board is represented with an array of 40 `Space` objects, each of which has a type and a counter for the number of times that it has been landed on.

Each deck is represented with two arrays of `Card` objects, one for the original deck and one for the draw pile. The deck array is automatically copied into the draw pile and reshuffled when the last card is drawn.

We enforced adherence to the chosen interpretation of the rules by ensuring that when a card is drawn it cannot be drawn again until the deck is reshuffled, and that the deck is only reshuffled after all cards have been drawn. Tests were written to ensure this behaviour.

A player's state is represented by the `Player` class, and consists of information regarding everything from the player's position, jail status, and strategy to the number of get out of jail cards, and doubles counts.

### Jail Strategies

The two jail strategies are handled in `Simulation.Context.Run()`. The only code that is related to handling the differences between the strategies is a single `if` statement:

```C#
if (!Player.UsingStrategyA && dice0 != dice1 && ++Player.DoubleAttempts < 3) continue;
```

where `continue` immediately ends the current turn.

## 3. Results – Jasey

Below is a table showcasing the average amount of times a square was landed on for both strategies after running 10 runs of N = 1,000,000. N being the amount of turns the player makes. The top 5 squares that were landed on the most are highlighted. 

|**Sq**|**Board Space**|**Strategy A**<br>**Count**|**Strategy A**<br>**(%)**|**Strategy B**<br>**Count**|**Strategy B**<br>**(%)**|
|---|---|---|---|---|---|
|**0**|**GO**|**31,401**|**3.14%**|**31,413**|**3.14%**|
|1|Mediterranea<br>n Avenue|23,803|2.38%|23,910|2.39%|
|2|Community<br>Chest 1|21,392|2.14%|21,396|2.14%|
|3|Baltic Avenue|24,898|2.49%|24,834|2.48%|
|4|Income Tax|26,781|2.68%|26,850|2.69%|
|5|Reading<br>Railroad|25,714|2.57%|25,705|2.57%|
|6|Oriental<br>Avenue|25,817|2.58%|25,806|2.58%|
|7|Chance 1|11,345|1.13%|11,318|1.13%|
|8|Vermont<br>Avenue|25,496|2.55%|25,588|2.56%|
|9|Connecticut<br>Avenue|24,994|2.50%|24,930|2.49%|
|**10**|**Jail / Just**<br>**Visiting**|**36,293**|**3.63%**|**36,312**|**3.63%**|
|**11**|**St. Charles**<br>**Place**|**29,049**|**2.90%**|**29,155**|**2.92%**|
|12|Electric<br>Company|25,777|2.58%|25,696|2.57%|
|13|States<br>Avenue|23,973|2.40%|23,991|2.40%|
|14|Virginia<br>Avenue|25,823|2.58%|25,902|2.59%|



|**Sq**|**Board Space**|**Strategy A**<br>**Count**|**Strategy A**<br>**(%)**|**Strategy B**<br>**Count**|**Strategy B**<br>**(%)**|
|---|---|---|---|---|---|
|**15**|**Pennsylvani**<br>**a Railroad**|**28,178**|**2.82%**|**28,141**|**2.81%**|
|16|St. James<br>Place|25,718|2.57%|25,640|2.56%|
|17|Community<br>Chest 2|11,572|1.16%|11,581|1.16%|
|18|Tennessee<br>Avenue|26,731|2.67%|26,718|2.67%|
|19|New York<br>Avenue|26,470|2.65%|26,420|2.64%|
|20|Free Parking|26,145|2.61%|26,033|2.60%|
|21|Kentucky<br>Avenue|25,379|2.54%|25,471|2.55%|
|22|Chance 2|26,556|2.66%|26,588|2.66%|
|23|Indiana<br>Avenue|24,189|2.42%|24,012|2.40%|
|**24**|**Illinois**<br>**Avenue**|**28,591**|**2.86%**|**28,527**|**2.85%**|
|25|B&O Railroad|27,427|2.74%|27,521|2.75%|
|26|Atlantic<br>Avenue|24,433|2.44%|24,487|2.45%|
|27|Ventnor<br>Avenue|21,840|2.18%|21,806|2.18%|
|28|Water Works|25,248|2.52%|25,253|2.53%|
|29|Marvin<br>Gardens|27,257|2.73%|27,142|2.71%|
|30|Go To Jail|25,768|2.58%|25,729|2.57%|



|**Sq**|**Board Space**|**Strategy A**<br>**Count**|**Strategy A**<br>**(%)**|**Strategy B**<br>**Count**|**Strategy B**<br>**(%)**|
|---|---|---|---|---|---|
|31|Pacific<br>Avenue|25,742|2.57%|25,718|2.57%|
|32|North<br>Carolina<br>Avenue|11,190|1.12%|11,228|1.12%|
|33|Community<br>Chest 3|25,314|2.53%|25,508|2.55%|
|34|Pennsylvania<br>Avenue|24,848|2.48%|24,892|2.49%|
|35|Short Line|27,759|2.78%|27,727|2.77%|
|36|Chance 3|24,197|2.42%|24,251|2.43%|
|37|Park Place|23,872|2.39%|23,746|2.37%|
|38|Luxury Tax|25,089|2.51%|25,028|2.50%|
|39|Boardwalk|27,931|2.79%|28,022|2.80%|



Most Frequently Landed-On Squares (n = 100,000 and n = 1,000,000) 

For large values of  ( 𝑛 **100,000** and **1,000,000** turns), both **Strategy A** and **Strategy B** converge to the same five most frequently landed-on squares across our simulation runs: 

1. **Square 10 (Jail / Just Visiting): ~3.63%** (36,293 average landings at 𝑛= 1, 000, 000 in Strategy A; 36,312 in Strategy B) 

2. **Square 0 (GO): ~3.14%** (31,401 average landings in Strategy A; 31,413 in Strategy B) 

3. **Square 11 (St. Charles Place): ~2.91%** (29,049 average landings in Strategy A; 29,155 in Strategy B) 

4. **Square 24 (Illinois Avenue): ~2.86%** (28,591 average landings in Strategy A; 28,527 in Strategy B) 

5. **Square 15 (Pennsylvania Railroad): ~2.82%** (28,178 average landings in Strategy A; 28,141 in Strategy B) 

## **Key Observations from Our Data** 

- **Consistency Across Large 𝑛:** Between 𝑛= 100, 000 and 𝑛= 1, 000, 000 These five squares consistently hold the highest landing frequencies, with their percentages stabilizing within **± 0.02%** as sample size increases. 

- **Why Square 10 and Square 0 Lead: Square 10 (Jail)** acts as a central collection point because players are routed there via "Go To Jail" events, cards, and rolling three consecutive doubles, while **Square 0 (GO)** receives additional traffic from _"Advance to GO"_ card effects on top of regular dice movement. 

- **Why Strategy A and Strategy B Produce Similar Rankings:** Because our simulation only increments a square's landing count when a turn results in active board movement (skipping stays turns in Jail under Strategy B), both strategies yield nearly identical steady-state distributions. 

# Note whether the runs converge and how that was determined 

There was convergence at around n = 100,000  and then there was minimal variation up to n = 1,000,000. At small sample sizes there was very little convergence and the square counts fluctuated greatly. However because of the law of large numbers which dictates that the more one runs an experiment the closer results will get to the actual probability. This essentially means that because we where rolling so many dice and pulling so many cards after a while the runs began to converge where at the start they were very random. We determined this by the decrease in percentage variation once we began running more and more simulated turns. 

# Summarize the results of the 20 simulations 

## **Consistent Top-5 Highest-Traffic Squares:** 

Across both strategies at large sample sizes (n = 100,000 and n = 1,000,000), the same five squares consistently recorded the highest landing frequencies: 

- #1 Square 10 (Jail / Just Visiting): 3.64% in Strategy A | 3.63% in Strategy B 

- #2 Square 0 (GO): 3.15% in Strategy A | 3.15% in Strategy B 

- #3 Square 11 (St. Charles Place): 2.91% in Strategy A | 2.91% in Strategy B 

- #4 Square 24 (Illinois Avenue): 2.86% in Strategy A | 2.86% in Strategy B 

- #5 Square 15 (Pennsylvania Railroad): 2.82% in Strategy A | 2.82% in Strategy B 

## **Lowest-Traffic Squares:** 

Card-draw spaces located at Square 32 (1.12%), Square 7 (1.13%), and Square 17 (1.16%) consistently recorded the lowest landing frequencies across all 20 runs because drawing movement cards frequently redirects the player onto other spaces before the turn ends. 

## **Comparison of Strategy A vs. Strategy B:** 

Both strategies converged to virtually identical steady-state distributions across all 40 squares (differing by less than 0.02 percentage points on every space at n = 1,000,000). Because our simulation logs a landing count when a turn concludes movement on a square (rather than double-counting stationary turns spent waiting in Jail under Strategy B), exiting Jail immediately versus waiting up to three turns does not alter the relative distribution of active board landings. 

## **Convergence Across Sample Sizes:** 

While small-sample runs (n = 1,000) exhibited noticeable variance (up to ± 0.40% fluctuation between runs), every simulation converged by n = 100,000, with square percentages shifting by less than 0.025 percentage points when extended to n = 1,000,000 in accordance with the Law of Large Numbers. 

## **Supporting Datasets** 

results.csv: Contains the aggregated landing percentages across all 10 simulations at each turn checkpoint (A1000–B1000000) for all 40 board squares. 

## 4. Discussion / Analysis – Tristan

### Convergence for Strategy A

As the number of turns increased, the average difference decreased going from 0.14475 at 10,000 runs to 0.042804 at 100,000 runs and then further all the way down to 0.01086 at 1,000,000 runs. Indicating that the results approach stabilization as n increases.

### Distribution Stability

The simulation appears to approach stabilization once n reached 100,000 and above, where the average difference came down to 0.01086 percentage points. This was determined by comparing the average difference in landing probabilities between consecutive simulation sizes.

### Comparison of Strategy A and Strategy B

At n = 1,000,000 the top 5 squares most visited under each of the monopoly landing strategies are identical for Strategy A and Strategy B. These are:

- A: [10, 0, 11, 24, 15]
- B: [10, 0, 11, 24, 15]

 below is a graph of the landing percentages for n = 1,000,000 for both strategies of each square.

![Monopoly Landing Distribution Difference Between Strategies](strategy-comparison.png)

These results indicate that a difference in jail strategy did not significantly affect which squares were most landed on, with the highest difference being on square 10 (Jail), where Strategy A was 3.62433% compared to Strategy B's 3.64352%, a difference of only 0.01919 percentage points. Squares 7 and 21 also showed relatively large differences of 0.01409 and 0.01302 percentage points respectively. Both strategies featured square 10 (Jail) as the most frequented square.

### Effect of Jail Strategy

Theoretically, the choice of jail strategy should impact which squares are most commonly visited due to changing when the player resumes movement, where attempting to roll doubles leads to a different distribution of potential movement distances than leaving Jail immediately.

But in our simulation this predicted difference was not particularly noticeable, with the most visited squares being the same across the different strategies and the differences in landing probabilities being marginal.

The squares near Jail like Illinois Avenue, St. Charles Place, and Boardwalk, showed very little difference in landing probabilities (being 0.00178, 0.00112, and 0.00398 percentage points respectively). Which suggests that the jail strategy that was used had very little influence on the overall landing distribution in our simulation.

### Implications of Simulating Multiple Players

Since we’re not accounting for interactions between players in our simulation, we wouldn’t expect the number of players to greatly affect the results.

Although players share the same Chance and Community Chest decks so their draws are dependent, but in the long term, the effects would even out for most of the squares, meaning that to an approximation, the results would be the same.

Also, if a larger number of players was being simulated, then this may lead to less fluctuation with fewer turns per player (although this would not change the actual answers to questions 1-3 since player interactions are ignored).

### Effect of Sample Size and the Law of Large Numbers

According to the Law of Large Numbers, as the number of turns increases, the resulting landing probabilities should begin to approach their underlying probabilities. This can be seen in our simulation where the average difference consistently decreases as n increases, with both strategies approaching stabilization.

### Differences Between Simulation Runs

| Simulation transition | Strategy A | Strategy B |
|---|---:|---:|
| 1,000 to 10,000 | 0.144750 | 0.124700 |
| 10,000 to 100,000 | 0.042805 | 0.030993 |
| 100,000 to 1,000,000 | 0.010860 | 0.010179 |

As shown in the graph above, the landing probability differences between the two strategies decrease significantly as n increases. The biggest differences are when transitioning from 1,000 to 10,000 simulations, with Strategy B’s differences being slightly smaller at every step.

## 5. Conclusion – Tristan

- In conclusion, our simulation found that despite the game of monopoly be largely determined by a non stop series of random chances, if given enough turns patterns begin to emerge. Where the landing probabilities become distinct and predictable and approach a point of stability. additionally our simulation show cased that the choice of jail strategy didn't have too big of a sway over landing probability distribution.

- This project is a prime example for how simulation can be used to tackle complex situations where there is a large degree of random factors influencing an outcome. Despite this randomness the Law of large Numbers explains that patterns are bound to emerge where random fluctuation reach a point of insignificance and empirical probabilities can be found.
 
## 6. Summary of Work Done / Lessons Learned – Thaddeus

The simulation was fairly simple to implement. The biggest simplification was the exclusion of money. Without money, the logic for getting out of jail was quite a bit easier to implement. One thing that did work well was separating the data for each simulation. This not only allowed us to run all the simulations in parallel, but also made it easier to ensure that no data from one simulation 'leaked' into another to ruin our results. Something that did not work well is the `Deck` and `Player` classes. The `Player` class can easily be, and probably should be, folded into the `Context` class. The only case in which we would want a distinct `Player` class is if we wanted to run a simulation with multiple players. Since this was out of scope for this project, that simplification would have been beneficial. Furthermore, the `Deck` class contains two copies of the cards. Only one copy is needed. Because we do not actually erase the cards as they are drawn, we could have just reshuffled the draw pile in place and updated the counter rather than keeping the original around and copying like we did.

## 7. Sources – All Team Members

Alamy Limited. (n.d.). _Monopoly_ . Alamy images. Alamy.Com. Retrieved December 11, 2026, from https://www.alamy.com/stock-photo-monopoly-26595286.html 

Hasbro. (n.d.). _MONOPOLY property trading game from Parker Brothers”_ . Retrieved December 

11, 2026, from https://www.hasbro.com/common/instruct/00009.pdf 

Jenni. (2022, March 11). _List of all monopoly chance & community chest cards (including new cards for 2021)_ . Monopoly Land. https://www.monopolyland.com/list-monopoly-chancecommunity-chest-cards/ 

Pishro-Nik, H. (2014, August 24). _Law of Large Numbers_ . Www.Probabilitycourse.Com. https:// 

www.probabilitycourse.com/chapter7/7_1_1_law_of_large_numbers.php 
