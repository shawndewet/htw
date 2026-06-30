namespace HuntTheWumpus.Engine;

public sealed record PlayerView
{
    private static readonly IReadOnlyList<HazardWarning> NoWarnings = Array.AsReadOnly(Array.Empty<HazardWarning>());
    private static readonly IReadOnlyList<int> NoTunnels = Array.AsReadOnly(Array.Empty<int>());

    private PlayerView(
        PlayerPrompt prompt,
        IReadOnlyList<HazardWarning> warnings,
        int? currentRoom,
        IReadOnlyList<int> tunnels,
        int? arrowsRemaining,
        TerminalOutcomeReason? terminalOutcomeReason)
    {
        Prompt = prompt;
        Warnings = warnings;
        CurrentRoom = currentRoom;
        Tunnels = tunnels;
        ArrowsRemaining = arrowsRemaining;
        TerminalOutcomeReason = terminalOutcomeReason;
    }

    public PlayerPrompt Prompt { get; }

    public IReadOnlyList<HazardWarning> Warnings { get; }

    public int? CurrentRoom { get; }

    public IReadOnlyList<int> Tunnels { get; }

    public int? ArrowsRemaining { get; }

    public TerminalOutcomeReason? TerminalOutcomeReason { get; }

    public static PlayerView StartupInstructionsChoice()
    {
        return new PlayerView(
            PlayerPrompt.StartupInstructionsChoice,
            NoWarnings,
            currentRoom: null,
            NoTunnels,
            arrowsRemaining: null,
            terminalOutcomeReason: null);
    }

    public static PlayerView StableTurn(
        IEnumerable<HazardWarning> warnings,
        int currentRoom,
        IEnumerable<int> tunnels,
        int arrowsRemaining)
    {
        ArgumentNullException.ThrowIfNull(warnings);
        ArgumentNullException.ThrowIfNull(tunnels);

        return new PlayerView(
            PlayerPrompt.StableTurn,
            Array.AsReadOnly(warnings.ToArray()),
            currentRoom,
            Array.AsReadOnly(tunnels.ToArray()),
            arrowsRemaining,
            terminalOutcomeReason: null);
    }

    public static PlayerView ActionChoice()
    {
        return new PlayerView(
            PlayerPrompt.ActionChoice,
            NoWarnings,
            currentRoom: null,
            NoTunnels,
            arrowsRemaining: null,
            terminalOutcomeReason: null);
    }

    public static PlayerView MoveDestinationChoice()
    {
        return new PlayerView(
            PlayerPrompt.MoveDestinationChoice,
            NoWarnings,
            currentRoom: null,
            NoTunnels,
            arrowsRemaining: null,
            terminalOutcomeReason: null);
    }

    public static PlayerView TerminalOutcome(TerminalOutcomeReason reason)
    {
        return new PlayerView(
            PlayerPrompt.TerminalOutcome,
            NoWarnings,
            currentRoom: null,
            NoTunnels,
            arrowsRemaining: null,
            reason);
    }
}

public enum PlayerPrompt
{
    StartupInstructionsChoice,
    StableTurn,
    ActionChoice,
    MoveDestinationChoice,
    TerminalOutcome
}

public enum HazardWarning
{
    Wumpus,
    Bats,
    Pit
}

public enum TerminalOutcomeReason
{
    FallenInPit
}
