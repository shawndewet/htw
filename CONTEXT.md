# Hunt the Wumpus

This context defines the domain language for a faithful recreation of Gregory Yob's Hunt the Wumpus.

## Language

**Faithful Implementation**:
A version of Hunt the Wumpus whose gameplay behavior matches the original 1973/1975 rules captured for this project unless a deviation is explicitly accepted.
_Avoid_: Simplified port, inspired-by variant

**Original Cave**:
The fixed 20-room dodecahedral cave used by classic Hunt the Wumpus, where each numbered room has exactly three tunnels and the topology does not vary between games.
_Avoid_: Procedural map, alternate topology, grid

**Numbered Room Interface**:
The player-facing presentation of the cave as a current room number plus three numbered tunnel destinations in canonical adjacency-list order, without directions, coordinates, or spatial labels.
_Avoid_: Compass directions, coordinate grid, minimap-driven navigation

**Text-Only Game**:
A presentation of play through text prompts, room numbers, command input, and feedback phrases, without graphical maps or spatial UI affordances.
_Avoid_: Graphical shell, map view

**Crooked Arrow**:
The player's ranged attack, specified as a length from one to five rooms plus an intended numbered-room path; it may turn through tunnels, deviate randomly on invalid segments, kill the Wumpus on contact, or kill the player if it enters the player's room after launch. In valid live play, the Wumpus and player do not share a room outside Wumpus Wake resolution.
_Avoid_: Adjacent-only shot, straight shot

**Same Setup Replay**:
A replay option available after any terminal game that restarts from the previous game's initial placement snapshot for the player, Wumpus, pits, and bats, with five arrows and fresh later random events.
_Avoid_: Deterministic replay, seeded replay

**Wumpus Wake**:
The event caused by either entering the Wumpus's room or shooting an arrow; the Wumpus then chooses uniformly among staying put or moving to one of its three neighboring rooms, and the player loses only if the Wumpus shares the player's room after that choice.
_Avoid_: Immediate Wumpus entry death

**Room Arrival**:
The player reaching a room by movement or bat transport, after which any hazard in that room is resolved.
_Avoid_: Movement-only entry

**Hazard Resolution**:
The repeated handling of the player's current room after arrival until the game reaches a terminal state or the player occupies a room without an active hazard; Wumpus encounters are resolved before static hazards, and bat transport chooses uniformly from all 20 rooms and may return the player to the same bat room.
_Avoid_: Single-pass hazard check

**Arrow Exhaustion**:
The loss condition reached immediately after a missed shot consumes the player's final arrow and no earlier terminal outcome has occurred.
_Avoid_: Empty-quiver warning, next-turn loss

**Non-Terminal Miss**:
A completed crooked-arrow shot that hits neither the Wumpus nor the player, after which the Wumpus wakes and the arrow may be exhausted.
_Avoid_: Wumpus movement after terminal shot

**Invalid Command**:
A player input that cannot start a valid move or shot and is rejected without consuming a turn, arrow, or random event.
_Avoid_: Penalty turn, forced random move

**Turn**:
One accepted player move or shot plus all resulting hazard resolution, arrow resolution, Wumpus wake movement, and terminal outcome checks before the next prompt.
_Avoid_: Prompt attempt, hazard sub-turn

**Turn Event**:
A player-visible domain output describing a consequential step within a turn, such as a bat snatch, arrow hit, arrow miss, or terminal hazard; transient room numbers, non-terminal arrow paths, and non-terminal Wumpus wake details are not revealed unless the turn stabilizes and the normal prompt shows the current room.
_Avoid_: Terminal reason overload

**Terminal Outcome**:
A win or loss result, including a distinct reason, that ends the current game immediately and prevents any later checks or random events in the same turn.
_Avoid_: Accumulated outcomes, post-loss effects

**Invalid Arrow Segment**:
A requested step in an already-fired crooked arrow path that is not connected to the arrow's current room, causing the arrow to choose any valid tunnel at random for that step, including the room it just came from.
_Avoid_: Rejected arrow command

**Shot Command**:
A player command that fires a crooked arrow with a length from one to five and exactly one valid room number per arrow step; path connectivity is resolved only after the shot is fired.
_Avoid_: Prevalidated arrow path

**Canonical Feedback Phrase**:
A gameplay message whose wording is preserved by presentation mapping where the canonical spec names it, especially hazard warnings and terminal outcome messages.
_Avoid_: Verbatim instruction prose

**Room Number**:
The domain identifier for a cave room, represented as an integer from 1 through 20.
_Avoid_: Zero-based room index

**Initial Placement**:
The random assignment of the player, Wumpus, two pits, and two bat rooms to six distinct room numbers at the start of a game.
_Avoid_: Safe-start placement, adjacency-filtered setup

**Static Hazard**:
A pit or bat room that is fixed after initial placement and does not move during the game.
_Avoid_: Moving bat colony, moving pit

**Wumpus Hazard Immunity**:
The rule that pits and bats do not affect the Wumpus, even when the Wumpus occupies a pit or bat room after moving.
_Avoid_: Wumpus hazard resolution

**Adjacent Hazard Warning**:
A warning phrase shown at the start of a stable turn, once per hazard type when any matching hazard occupies a room directly connected to the player's current room; multiple warning phrases appear in fixed order: Wumpus, bats, then pit.
_Avoid_: Directional hint, distance hint
