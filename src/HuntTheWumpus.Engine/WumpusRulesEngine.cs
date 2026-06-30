namespace HuntTheWumpus.Engine;

public sealed class WumpusRulesEngine : IWumpusRulesEngine
{
    private readonly Random _random;
    private InitialPlacement? _initialPlacement;
    private HiddenGameState _state;

    internal WumpusRulesEngine(HiddenGameState state, Random random)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(random);

        _state = state;
        _random = random;
    }

    private WumpusRulesEngine(InitialPlacement initialPlacement, Random random)
    {
        ArgumentNullException.ThrowIfNull(initialPlacement);
        ArgumentNullException.ThrowIfNull(random);

        _initialPlacement = initialPlacement;
        _state = HiddenGameState.FromInitialPlacement(initialPlacement);
        _random = random;
    }

    public static WumpusRulesEngine CreateNew()
    {
        return CreateNew(Random.Shared);
    }

    public static WumpusRulesEngine CreateNew(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return new WumpusRulesEngine(InitialPlacement.CreateRandom(random), random);
    }

    public static WumpusRulesEngine CreateFromInitialPlacement(InitialPlacement placement)
    {
        return CreateFromInitialPlacement(placement, Random.Shared);
    }

    public static WumpusRulesEngine CreateFromInitialPlacement(InitialPlacement placement, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return new WumpusRulesEngine(placement, random);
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

    public PlayerView ChooseSameSetupReplay(bool useSameSetup)
    {
        if (!useSameSetup || _initialPlacement is null)
        {
            _initialPlacement = InitialPlacement.CreateRandom(_random);
        }

        _state = HiddenGameState.FromInitialPlacement(_initialPlacement);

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

        return ApplyCommandResult(_state.ResolveArrival(_random), validateInvariants: true);
    }

    public PlayerView ShootArrow(IReadOnlyList<int> path)
    {
        _state.ThrowIfCommandAgainstTerminalGame();

        var isAcceptedCommand = HiddenGameState.IsAcceptedArrowPath(path);
        return ApplyCommandResult(_state.ShootArrow(path, _random), validateInvariants: isAcceptedCommand);
    }

    internal HiddenGameState InspectHiddenState()
    {
        return _state;
    }

    private PlayerView ApplyCommandResult(ArrivalResult result, bool validateInvariants)
    {
        _state = result.State;

        if (validateInvariants)
        {
            _state.ThrowIfInvariantViolation();
        }

        return result.PlayerView;
    }
}
