namespace HuntTheWumpus.Engine;

public sealed class WumpusRulesEngine : IWumpusRulesEngine
{
    private readonly Random _random;
    private HiddenGameState _state;

    internal WumpusRulesEngine(HiddenGameState state, Random random)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(random);

        _state = state;
        _random = random;
    }

    public static WumpusRulesEngine CreateNew()
    {
        return new WumpusRulesEngine(HiddenGameState.CreateInitialState(), Random.Shared);
    }

    public static WumpusRulesEngine CreateNew(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return new WumpusRulesEngine(HiddenGameState.CreateInitialState(random), random);
    }

    public static WumpusRulesEngine CreateFromInitialPlacement(InitialPlacement placement)
    {
        return CreateFromInitialPlacement(placement, Random.Shared);
    }

    public static WumpusRulesEngine CreateFromInitialPlacement(InitialPlacement placement, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return new WumpusRulesEngine(HiddenGameState.FromInitialPlacement(placement), random);
    }

    public PlayerView Start()
    {
        return _state.CreateStartupPlayerView();
    }

    public PlayerView ChooseStartupInstructions(bool showInstructions)
    {
        _ = showInstructions;

        return _state.CreateStableTurnPlayerView();
    }

    public PlayerView MoveTo(int destinationRoom)
    {
        _state.ThrowIfCommandAgainstTerminalGame();

        var currentView = _state.CreateStableTurnPlayerView();

        if (!currentView.Tunnels.Contains(destinationRoom))
        {
            return currentView;
        }

        _state = _state.MoveTo(destinationRoom);
        var arrivalResult = _state.ResolveArrival(_random);
        _state = arrivalResult.State;
        _state.ThrowIfInvariantViolation();

        return arrivalResult.PlayerView;
    }

    public PlayerView ShootArrow(IReadOnlyList<int> path)
    {
        _state.ThrowIfCommandAgainstTerminalGame();

        var isAcceptedCommand = HiddenGameState.IsAcceptedArrowPath(path);
        var shotResult = _state.ShootArrow(path, _random);
        _state = shotResult.State;
        if (isAcceptedCommand)
        {
            _state.ThrowIfInvariantViolation();
        }

        return shotResult.PlayerView;
    }

    internal HiddenGameState InspectHiddenState()
    {
        return _state;
    }
}
