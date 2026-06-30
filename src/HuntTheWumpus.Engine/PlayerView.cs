namespace HuntTheWumpus.Engine;

public sealed record PlayerView
{
    private static readonly IReadOnlyList<HazardWarning> NoWarnings = Array.AsReadOnly(Array.Empty<HazardWarning>());
    private static readonly IReadOnlyList<int> NoTunnels = Array.AsReadOnly(Array.Empty<int>());
    private static readonly IReadOnlyList<TurnEvent> NoTurnEvents = Array.AsReadOnly(Array.Empty<TurnEvent>());

    private PlayerView(
        PlayerPrompt prompt,
        IReadOnlyList<TurnEvent> turnEvents,
        IReadOnlyList<HazardWarning> warnings,
        int? currentRoom,
        IReadOnlyList<int> tunnels,
        int? arrowsRemaining,
        TerminalOutcomeReason? terminalOutcomeReason)
    {
        Prompt = prompt;
        TurnEvents = turnEvents;
        Warnings = warnings;
        CurrentRoom = currentRoom;
        Tunnels = tunnels;
        ArrowsRemaining = arrowsRemaining;
        TerminalOutcomeReason = terminalOutcomeReason;
    }

    public PlayerPrompt Prompt { get; }

    public IReadOnlyList<TurnEvent> TurnEvents { get; }

    public IReadOnlyList<HazardWarning> Warnings { get; }

    public int? CurrentRoom { get; }

    public IReadOnlyList<int> Tunnels { get; }

    public int? ArrowsRemaining { get; }

    public TerminalOutcomeReason? TerminalOutcomeReason { get; }

    public static PlayerView StartupInstructionsChoice()
    {
        return CreatePromptOnly(PlayerPrompt.StartupInstructionsChoice);
    }

    public static PlayerView StableTurn(
        IEnumerable<HazardWarning> warnings,
        int currentRoom,
        IEnumerable<int> tunnels,
        int arrowsRemaining,
        IEnumerable<TurnEvent>? turnEvents = null)
    {
        ArgumentNullException.ThrowIfNull(warnings);
        ArgumentNullException.ThrowIfNull(tunnels);

        return new PlayerView(
            PlayerPrompt.StableTurn,
            CopyTurnEvents(turnEvents),
            Array.AsReadOnly(warnings.ToArray()),
            currentRoom,
            Array.AsReadOnly(tunnels.ToArray()),
            arrowsRemaining,
            terminalOutcomeReason: null);
    }

    public static PlayerView ActionChoice()
    {
        return CreatePromptOnly(PlayerPrompt.ActionChoice);
    }

    public static PlayerView MoveDestinationChoice()
    {
        return CreatePromptOnly(PlayerPrompt.MoveDestinationChoice);
    }

    public static PlayerView SameSetupChoice()
    {
        return CreatePromptOnly(PlayerPrompt.SameSetupChoice);
    }

    public static PlayerView ShootLengthChoice()
    {
        return CreatePromptOnly(PlayerPrompt.ShootLengthChoice);
    }

    public static PlayerView ShootRoomChoice()
    {
        return CreatePromptOnly(PlayerPrompt.ShootRoomChoice);
    }

    public static PlayerView TerminalOutcome(
        TerminalOutcomeReason reason,
        IEnumerable<TurnEvent>? turnEvents = null)
    {
        return new PlayerView(
            PlayerPrompt.TerminalOutcome,
            CopyTurnEvents(turnEvents),
            NoWarnings,
            currentRoom: null,
            NoTunnels,
            arrowsRemaining: null,
            reason);
    }

    private static IReadOnlyList<TurnEvent> CopyTurnEvents(IEnumerable<TurnEvent>? turnEvents)
    {
        return turnEvents is null
            ? NoTurnEvents
            : Array.AsReadOnly(turnEvents.ToArray());
    }

    private static PlayerView CreatePromptOnly(PlayerPrompt prompt)
    {
        return new PlayerView(
            prompt,
            NoTurnEvents,
            NoWarnings,
            currentRoom: null,
            NoTunnels,
            arrowsRemaining: null,
            terminalOutcomeReason: null);
    }
}

public enum PlayerPrompt
{
    StartupInstructionsChoice,
    StableTurn,
    ActionChoice,
    MoveDestinationChoice,
    SameSetupChoice,
    ShootLengthChoice,
    ShootRoomChoice,
    TerminalOutcome
}

public enum HazardWarning
{
    Wumpus,
    Bats,
    Pit
}

public enum TurnEvent
{
    BatSnatch
}

public enum TerminalOutcomeReason
{
    FallenInPit,
    WumpusEaten,
    KilledWumpus,
    SelfShot,
    ArrowExhaustion
}
