namespace HuntTheWumpus.Engine;

internal sealed record HiddenGameState(
    int PlayerRoom,
    int WumpusRoom,
    IReadOnlyList<int> PitRooms,
    IReadOnlyList<int> BatRooms,
    int ArrowsRemaining)
{
    private const int StartingArrowCount = 5;
    private const int MinimumArrowPathLength = 1;
    private const int MaximumArrowPathLength = 5;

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

    public PlayerView CreateStableTurnPlayerView(IEnumerable<TurnEvent>? turnEvents = null)
    {
        var tunnels = OriginalCave.TunnelsFrom(PlayerRoom);
        var warnings = CreateWarnings(tunnels);

        return PlayerView.StableTurn(
            warnings,
            PlayerRoom,
            tunnels,
            ArrowsRemaining,
            turnEvents);
    }

    public HiddenGameState MoveTo(int destinationRoom)
    {
        return this with { PlayerRoom = destinationRoom };
    }

    public ArrivalResult ShootArrow(IReadOnlyList<int> path, Random random)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(random);

        if (path.Count is < MinimumArrowPathLength or > MaximumArrowPathLength ||
            path.Any(room => !OriginalCave.ContainsRoom(room)))
        {
            return CreateStableArrowResult();
        }

        var arrowRoom = PlayerRoom;

        foreach (var requestedRoom in path)
        {
            var tunnels = OriginalCave.TunnelsFrom(arrowRoom);
            arrowRoom = tunnels.Contains(requestedRoom)
                ? requestedRoom
                : tunnels[random.Next(0, tunnels.Count)];

            if (arrowRoom == WumpusRoom)
            {
                return CreateTerminalArrowResult(TerminalOutcomeReason.KilledWumpus);
            }

            if (arrowRoom == PlayerRoom)
            {
                return CreateTerminalArrowResult(TerminalOutcomeReason.SelfShot);
            }
        }

        return ResolveMissedArrow(random);
    }

    public ArrivalResult ResolveArrival(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        var currentState = this;
        var turnEvents = new List<TurnEvent>();

        while (true)
        {
            if (currentState.PlayerRoom == currentState.WumpusRoom)
            {
                currentState = currentState.WakeWumpus(random);
            }

            if (currentState.PlayerRoom == currentState.WumpusRoom)
            {
                return currentState.CreateTerminalArrival(TerminalOutcomeReason.WumpusEaten, turnEvents);
            }

            if (currentState.PitRooms.Contains(currentState.PlayerRoom))
            {
                return currentState.CreateTerminalArrival(TerminalOutcomeReason.FallenInPit, turnEvents);
            }

            if (currentState.BatRooms.Contains(currentState.PlayerRoom))
            {
                turnEvents.Add(TurnEvent.BatSnatch);
                currentState = currentState with { PlayerRoom = random.Next(1, 21) };
                continue;
            }

            return new ArrivalResult(
                currentState,
                currentState.CreateStableTurnPlayerView(turnEvents));
        }
    }

    private HiddenGameState WakeWumpus(Random random)
    {
        var tunnels = OriginalCave.TunnelsFrom(WumpusRoom);
        var destinationIndex = random.Next(0, tunnels.Count + 1);

        var destinationRoom = WumpusRoom;
        if (destinationIndex > 0)
        {
            destinationRoom = tunnels[destinationIndex - 1];
        }

        return this with { WumpusRoom = destinationRoom };
    }

    private ArrivalResult ResolveMissedArrow(Random random)
    {
        var wokenState = WakeWumpus(random);
        if (wokenState.PlayerRoom == wokenState.WumpusRoom)
        {
            return wokenState.CreateTerminalArrowResult(TerminalOutcomeReason.WumpusEaten);
        }

        var spentState = wokenState with { ArrowsRemaining = wokenState.ArrowsRemaining - 1 };
        if (spentState.ArrowsRemaining == 0)
        {
            return spentState.CreateTerminalArrowResult(TerminalOutcomeReason.ArrowExhaustion);
        }

        return spentState.CreateStableArrowResult();
    }

    private ArrivalResult CreateTerminalArrival(
        TerminalOutcomeReason reason,
        IEnumerable<TurnEvent> turnEvents)
    {
        return new ArrivalResult(
            this,
            PlayerView.TerminalOutcome(reason, turnEvents));
    }

    private ArrivalResult CreateStableArrowResult()
    {
        return new ArrivalResult(this, CreateStableTurnPlayerView());
    }

    private ArrivalResult CreateTerminalArrowResult(TerminalOutcomeReason reason)
    {
        return new ArrivalResult(
            this,
            PlayerView.TerminalOutcome(reason));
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

internal sealed record ArrivalResult(HiddenGameState State, PlayerView PlayerView);
