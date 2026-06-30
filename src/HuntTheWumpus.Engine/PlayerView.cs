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
        int? arrowsRemaining)
    {
        Prompt = prompt;
        Warnings = warnings;
        CurrentRoom = currentRoom;
        Tunnels = tunnels;
        ArrowsRemaining = arrowsRemaining;
    }

    public PlayerPrompt Prompt { get; }

    public IReadOnlyList<HazardWarning> Warnings { get; }

    public int? CurrentRoom { get; }

    public IReadOnlyList<int> Tunnels { get; }

    public int? ArrowsRemaining { get; }

    public static PlayerView StartupInstructionsChoice()
    {
        return new PlayerView(
            PlayerPrompt.StartupInstructionsChoice,
            NoWarnings,
            currentRoom: null,
            NoTunnels,
            arrowsRemaining: null);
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
            arrowsRemaining);
    }
}

public enum PlayerPrompt
{
    StartupInstructionsChoice,
    StableTurn
}

public enum HazardWarning
{
    Wumpus,
    Bats,
    Pit
}
