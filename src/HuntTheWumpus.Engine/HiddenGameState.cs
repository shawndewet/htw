namespace HuntTheWumpus.Engine;

internal sealed record HiddenGameState(
    int PlayerRoom,
    int WumpusRoom,
    IReadOnlyList<int> PitRooms,
    IReadOnlyList<int> BatRooms,
    int ArrowsRemaining)
{
    private const int StartingArrowCount = 5;

    public static HiddenGameState CreateInitialState()
    {
        return FromInitialPlacement(InitialPlacement.CreateRandom(Random.Shared));
    }

    public static HiddenGameState FromInitialPlacement(InitialPlacement placement)
    {
        ArgumentNullException.ThrowIfNull(placement);

        return new HiddenGameState(
            placement.PlayerRoom,
            placement.WumpusRoom,
            placement.PitRooms,
            placement.BatRooms,
            StartingArrowCount);
    }

    public PlayerView CreateStartupPlayerView()
    {
        return PlayerView.StartupInstructionsChoice();
    }

    public PlayerView CreateStableTurnPlayerView()
    {
        var tunnels = OriginalCave.TunnelsFrom(PlayerRoom);
        var warnings = CreateWarnings(tunnels);

        return PlayerView.StableTurn(
            warnings,
            PlayerRoom,
            tunnels,
            ArrowsRemaining);
    }

    public HiddenGameState MoveTo(int destinationRoom)
    {
        return this with { PlayerRoom = destinationRoom };
    }

    public PlayerView CreateArrivalPlayerView()
    {
        if (PitRooms.Contains(PlayerRoom))
        {
            return PlayerView.TerminalOutcome(TerminalOutcomeReason.FallenInPit);
        }

        return CreateStableTurnPlayerView();
    }

    private IReadOnlyList<HazardWarning> CreateWarnings(IReadOnlyList<int> tunnels)
    {
        var warnings = new List<HazardWarning>();

        if (tunnels.Contains(WumpusRoom))
        {
            warnings.Add(HazardWarning.Wumpus);
        }

        if (BatRooms.Any(tunnels.Contains))
        {
            warnings.Add(HazardWarning.Bats);
        }

        if (PitRooms.Any(tunnels.Contains))
        {
            warnings.Add(HazardWarning.Pit);
        }

        return warnings;
    }
}
