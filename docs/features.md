# Hunt the Wumpus

**A faithful description of the original 1973 text-based game by Gregory Yob**

## Overview

*Hunt the Wumpus* is a turn-based, text-only adventure game in which the player explores a dark cave system of 20 interconnected rooms, using limited sensory warnings to locate and slay a hidden monster called the Wumpus with "crooked arrows," while avoiding two deadly hazards: bottomless pits and super bats. v1 should remain strictly text-only.

The game was created in early 1973 by Gregory Yob as a deliberate alternative to the grid-based hide-and-seek games (such as Hurkle, Mugwump, and Snark) popular at the time. Yob wanted a topological rather than Cartesian playfield. The caves are arranged as the vertices of a regular dodecahedron—each room has exactly three tunnels leading to other rooms. The layout is fixed and numbered so that dedicated players can (and were encouraged to) draw permanent maps.

The game was first shared via the People's Computer Company (PCC), published with source code and instructions in the October 1975 issue of *Creative Computing*, and republished in *The Best of Creative Computing, Volume 1* (1976). Tapes were sold by mail order.

## The Cave System

- **20 rooms**, numbered 1–20 for this implementation.
- **Topology**: Every room connects to exactly three others. The overall graph is that of the vertices of a dodecahedron (12 pentagonal faces). There is no "north," "up," or grid—only connectivity.
- The map is **fixed** across plays. Yob hoped players would create a "squashed dodecahedron" reference map. In practice, many players explored dynamically.
- At the beginning of a game the player, Wumpus, pits, and bats are placed randomly in six distinct rooms. Hazard adjacency to the player is allowed.
- An option exists after any terminal game to restart with the *identical* initial placement ("SAME SET UP (Y-N)?"). This resets all run state, including the player's current room, the Wumpus's current room, and the arrow count, while leaving later random events fresh.

### Canonical Room Graph

The canonical room graph is the dodecahedral node list from the published BASIC listing. Exits are shown in canonical adjacency-list order:

| Room | Tunnels |
| ---: | :--- |
| 1 | 2, 5, 8 |
| 2 | 1, 3, 10 |
| 3 | 2, 4, 12 |
| 4 | 3, 5, 14 |
| 5 | 1, 4, 6 |
| 6 | 5, 7, 15 |
| 7 | 6, 8, 17 |
| 8 | 1, 7, 9 |
| 9 | 8, 10, 18 |
| 10 | 2, 9, 11 |
| 11 | 10, 12, 19 |
| 12 | 3, 11, 13 |
| 13 | 12, 14, 20 |
| 14 | 4, 13, 15 |
| 15 | 6, 14, 16 |
| 16 | 15, 17, 20 |
| 17 | 7, 16, 18 |
| 18 | 9, 17, 19 |
| 19 | 11, 18, 20 |
| 20 | 13, 16, 19 |

Alternate cave topologies from later variants such as *Wumpus 2* and *Wumpus 3* are outside v1 scope and must not change the Original Cave behavior.

## Hazards

### Bottomless Pits (exactly two rooms)
- Entering the room causes instant death: "YYYIIIIEEEE . . . FELL IN PIT" followed by "HA HA HA - YOU LOSE!"
- Pit rooms are fixed after initial placement.
- **Warning** (when in an adjacent room): `I FEEL A DRAFT`

### Super Bats (exactly two rooms)
- Entering a bat room triggers: a bat snatches the player and drops them in a completely random room ("ZAP -- SUPER BAT SNATCH! ELSEWHEREVILLE FOR YOU!"). The new room may contain a pit or the Wumpus.
- Bat transport chooses uniformly from all rooms 1–20, including the current bat room, so bat transports may chain.
- Bat rooms are fixed after initial placement; only the player is transported.
- Bats do **not** affect the Wumpus.
- **Warning** (adjacent room): `BATS NEARBY`

### The Wumpus (exactly one room)
- A large, sleepy creature with "sucker feet" (immune to pits) that is too heavy for bats to lift.
- **Warning** (when one room away): `I SMELL A WUMPUS`

The caves are completely dark; the player receives no visual information about adjacent rooms beyond the three numbered exits and the hazard warnings.

## Wumpus Behavior

The Wumpus is normally asleep.

It wakes in exactly two cases:

1. The player **enters its room**.
2. The player **shoots an arrow** anywhere in the cave system.

When it wakes, it makes one choice:

- Moves to one of the three neighboring rooms (probability 0.75).
- Stays where it is (probability 0.25).

(Implementation note from Yob's description: it effectively chooses uniformly among its current room + three neighbors—four possibilities.)

If, after this move, the Wumpus is in the same room as the player, it eats the player ("It eats you whole" / "HA HA HA - YOU LOSE!").

If the player entered the Wumpus's room and the Wumpus moves away, the player survives that encounter. The next turn uses the Wumpus's new room for warnings and future arrow hits.

## Player Turn and Actions

A turn is one accepted player action plus all resulting consequences before the next prompt. Invalid commands are rejected without consuming a turn, arrow, or random event.

Turn resolution may produce an ordered sequence of player-visible events, such as bat snatches, bat drops, arrow hits, arrow misses, and terminal hazards. These events support faithful messages without changing the final terminal reason. Transient room numbers during hazard cascades, non-terminal arrow paths, and non-terminal Wumpus wake details are not revealed unless the turn stabilizes and the normal prompt shows the current room.

At the start of each turn the player is told:

- Any applicable warnings for hazards in the three adjacent rooms.
- Current room number.
- The three rooms reachable by tunnel, in canonical adjacency-list order.
- Number of arrows remaining.

The player then chooses **Move** or **Shoot** using the original single-letter commands `M` or `S`. Lowercase `m` and `s` are accepted by normalization; full words, blank input, and other commands are invalid.

### Move
- The player names one of the three connected rooms.
- Naming any other room, including the current room or a room outside 1–20, is an invalid command and is rejected without changing game state.
- Room-number prompts accept plain decimal integer text, with leading zeroes allowed. Decimals, words, labels such as `room 5`, and blank input are invalid.
- The player is transported there.
- Hazards (pit, bat, or Wumpus) are resolved immediately upon arrival.

### Shoot (Crooked Arrow)
- The player has exactly **five arrows** at the start of the game. Depleting them results in loss.
- The player first specifies the number of rooms (1 to 5) the arrow will travel.
- The player then names the sequence of rooms the arrow should traverse.
- A shot command is valid only when the arrow length is 1–5 and the player provides exactly one room number from 1–20 per arrow step. Invalid shot commands are rejected before the arrow is fired.
- Repeated rooms in the requested path are allowed, including the player's own room; self-hit is resolved during flight rather than rejected during command validation.
- The arrow follows the specified path:
  - It moves from room to room along the given numbers.
  - If the player names an existing room that has no direct tunnel from the arrow's current position, the arrow "moves at random to the next room" (selects a random valid exit from its present location, including the room it just came from).
- Outcomes:
  - Arrow enters the Wumpus's room → **Immediate win** ("AHA! YOU GOT THE WUMPUS!").
  - Arrow path enters the player's own current room after launch → player shoots self and loses.
  - Arrow completes its flight without hitting the Wumpus or the player → non-terminal miss. The Wumpus wakes and may move (see Wumpus Behavior). If the Wumpus then occupies the player's room, the player is eaten; otherwise, one arrow is spent and, if that was the final arrow, the player loses from arrow exhaustion.
- This multi-room "crooked" path mechanic (the arrow can turn corners according to the player's directions) is one of the game's signature and most distinctive features.

Terminal outcomes short-circuit the rest of the turn: an arrow hit on the Wumpus wins immediately, a self-hit loses immediately, and no later arrow exhaustion or Wumpus movement is processed.

Invalid input reprompts the same field without reprinting the stable-turn warnings or advancing state. For example, an invalid `M`/`S` choice repeats `SHOOT OR MOVE (S-M)?`, and an invalid move target repeats `WHERE TO?`.

### Hazard Resolution

When the player arrives in a room by movement or bat transport, hazards are resolved repeatedly until the game ends or the player occupies a room without an active current-room hazard.

- If the current room contains the Wumpus, resolve Wumpus wake-and-move first.
- If the player survives and the current room contains a pit, the player falls and loses.
- If the player survives and the current room contains bats, the player is transported to a random room and hazard resolution continues there.

Pits and bat rooms are mutually exclusive in valid game state because static hazards never move after setup. The Wumpus may later occupy a pit or bat room; pits and bats still do not affect it.

## Warnings and Information

Warnings are issued only at the start of a stable turn, after all prior action consequences are resolved, for hazards in rooms **immediately adjacent** (one tunnel away). The messages used in the original instructions are:

- Wumpus: `I SMELL A WUMPUS`
- Bats: `BATS NEARBY`
- Pit: `I FEEL A DRAFT`

Each warning phrase is printed at most once per turn, even if multiple adjacent rooms contain the same hazard type. Multiple different warnings can be printed in one turn, in fixed order: Wumpus, bats, then pit. The player must combine these clues with knowledge of the fixed map (or exploration) to triangulate the Wumpus's location.

No directional or distance information beyond adjacency is given.

## Winning and Losing Conditions

**Win**:
- Fire a crooked arrow that passes through the room containing the Wumpus.

**Lose**:
- Fall into a bottomless pit.
- Enter the Wumpus's room and it remains/eats you after waking.
- A missed arrow startles the Wumpus into moving onto your location.
- Get snatched by a bat into a pit or the Wumpus's room.
- Shoot yourself with your own arrow.
- Exhaust all five arrows without a successful hit.

Terminal outcomes should carry distinct result reasons, such as killed Wumpus, fallen in pit, eaten by Wumpus, self-shot, or arrow exhaustion, so the correct outcome message can be displayed. Bat transport may lead to a terminal hazard, but the terminal reason is the final hazard itself.

Loss outcomes show the specific cause message where one is canonical, followed by the generic taunt `HA HA HA - YOU LOSE!`. Win outcomes show the Wumpus success phrase without the loss taunt.

Specific terminal cause messages:

- Wumpus killed: `AHA! YOU GOT THE WUMPUS!`
- Pit fall: `YYYIIIIEEEE . . . FELL IN PIT`
- Wumpus eaten: `IT EATS YOU WHOLE!`
- Self-shot: `You shot yourself!`
- Arrow exhaustion: `You ran out of arrows.`

After a terminal game the game offers the chance to replay the same cave configuration with `SAME SET UP (Y-N)?`. `Y` restarts from the previous initial placement snapshot, while `N` starts a fresh random game. Lowercase `y` and `n` are accepted by normalization; full words and blank input are invalid.

v1 has no outer menu, quit command, or save/resume flow. The loop is optional instructions at startup, play game, terminal outcome, same-setup choice, then repeat.

## Sample Interaction (verbatim excerpts from the 1976 publication)

```
INSTRUCTIONS (Y-N)?Y
WELCOME TO 'HUNT THE WUMPUS'

THE WUMPUS LIVES IN A CAVE OF 20 ROOMS: EACH ROOM HAS 3 TUNNELS LEADING TO OTHER
ROOMS. (LOOK AT A DODECAHEDRON TO SEE HOW THIS WORKS. IF YOU DON'T KNOW WHAT A
DODECAHEDRON IS, ASK SOMEONE)

***
HAZARDS:

BOTTOMLESS PITS - TWO ROOMS HAVE BOTTOMLESS PITS IN THEM
IF YOU GO THERE: YOU FALL INTO THE PIT (& LOSE!)

SUPER BATS  - TWO OTHER ROOMS HAVE SUPER BATS. IF YOU GO THERE, A BAT GRABS YOU
AND TAKES YOU TO SOME OTHER ROOM AT RANDOM. (WHICH MIGHT BE TROUBLESOME)

WUMPUS:

THE WUMPUS IS NOT BOTHERED BY THE HAZARDS (HE HAS SUCKER FEET AND IS TOO BIG FOR
A BAT TO LIFT). USUALLY HE IS ASLEEP. TWO THINGS WAKE HIM UP: YOUR ENTERING HIS
ROOM OR YOUR SHOOTING AN ARROW.

IF THE WUMPUS WAKES, HE MOVES (P=0.75) ONE ROOM OR STAYS STILL (P=0.25). AFTER
THAT, IF HE IS WHERE YOU ARE, HE EATS YOU UP (& YOU LOSE!)

YOU:

EACH TURN YOU MAY MOVE OR SHOOT A CROOKED ARROW 
MOVING: YOU CAN GO ONE ROOM (THRU ONE TUNNEL)
ARROWS: YOU HAVE 5 ARROWS. YOU LOSE WHEN YOU RUN OUT.

EACH ARROW CAN GO FROM 1 TO 5 ROOMS: YOU AIM BY TELLING THE COMPUTER THE ROOMS
YOU WANT THE ARROW TO GO TO. IF THE ARROW CAN'T GO THAT WAY (IE NO TUNNEL) IT
MOVES AT RANDOM TO THE NEXT ROOM.

IF THE ARROW HITS THE WUMPUS: YOU WIN.

IF THE ARROW HITS YOU: YOU LOSE.

WARNINGS:

WHEN YOU ARE ONE ROOM AWAY FROM WUMPUS OR HAZARD, THE COMPUTER SAYS:

WUMPUS - 'I SMELL A WUMPUS'

BAT - 'BATS NEARBY'

PIT - 'I FEEL A DRAFT'
```

Later sample play excerpt:

```
SHOOT OR MOVE (S-M)?M WHERE TO?15

I SMELL A WUMPUS! YOU ARE IN ROOM 15 TUNNELS LEAD TO 6 14 16

SHOOT OR MOVE (S-M)?S NO. OF ROOMS(1-5)?1 ROOM #?16
AHA! YOU GOT THE WUMPUS! HEE HEE HEE - THE WUMPUS'LL GETCHA NEXT TIME!!
```

## Design Philosophy and Notes from the Creator

In his own article, Gregory Yob described the genesis: annoyance at repeated grid-based games, desire for a topological alternative, choice of the dodecahedron because it was his favorite Platonic solid, invention of the "crooked arrow" that could turn corners, addition of pits then bats, and finally giving the Wumpus limited mobility to keep the game interesting.

He observed that while he imagined players would carefully map and approach the Wumpus methodically from multiple directions, most players adopted more direct hunting tactics.

The game was intentionally simple, hackable, and extensible—Yob himself quickly produced *Wumpus 2* (additional cave topologies) and described *Wumpus 3*.

## Faithful Implementation Notes

Any recreation claiming fidelity to the original should include:

- The fixed 20-room dodecahedral graph (standard adjacency lists appear in many preserved BASIC listings).
- Random but distinct placement of exactly one Wumpus, two pits, two bats, and the player.
- "Same setup" replay option based on the initial placement snapshot.
- Full crooked-arrow mechanic: length 1–5 + explicit room path, with random deviation on invalid segments.
- Wumpus wake-and-move logic with the stated 0.75/0.25 probabilities (or equivalent 1-of-4 choice).
- Hazard immunity for the Wumpus.
- Exact warning phrases from the published instructions, deduplicated by hazard type and shown in fixed order.
- Five arrows maximum.
- Loss on arrow exhaustion, self-hit, pit, bat transport to hazard, or Wumpus eating the player, with terminal outcomes short-circuiting later checks.

Many later ports and programming-task versions simplify the shooting to "fire into one adjacent room only." This changes the character of the game significantly and deviates from the 1973/1975 original.

## Sources

- Gregory Yob, "Hunt The Wumpus," *The Best of Creative Computing*, Vol. 1 (1976), pp. 247–250 (includes Yob's own development story and verbatim instructions + sample run).
- People's Computer Company newsletters (1973).
- Original BASIC source listings published alongside the game description (1975).
- Contemporary accounts and faithful recreations that preserve the crooked-arrow path specification and dodecahedral topology.

This document was compiled to remain as faithful as possible to the rules, flavor text, and mechanics as originally published and described by the game's creator.

---

*May your arrows remain straight.* — Gregory Yob
