# Separate Player View From Hidden Game State

The game is split into a pure rules engine and a separate text UI/message layer. The engine exposes player-facing prompts, event identifiers, and terminal reasons separately from the full hidden game state; this prevents accidental leaks of Wumpus position, static hazard rooms, random arrow paths, and transient bat destinations while still allowing the engine to maintain exact internal state for rule resolution and tests.

The text UI owns command parsing, prompt retries, and canonical phrase mapping. The engine receives typed commands, validates command semantics, and returns structured invalid-command results for ordinary bad player input; exceptions and assertions are reserved for invariant violations and programmer errors.

The normal domain constructor enforces valid initial placement, while dedicated test/dev helpers may construct explicit states, including impossible states for low-level defensive tests. Development and test builds should run invariant checks after accepted commands to catch invalid room numbers, wrong hazard counts, overlapping static hazards, impossible player/Wumpus overlap, live zero-arrow states, and commands against terminal games.
