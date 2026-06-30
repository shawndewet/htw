namespace HuntTheWumpus.Engine;

public sealed class WumpusRulesEngine : IWumpusRulesEngine
{
    private HiddenGameState _state;

    private WumpusRulesEngine(HiddenGameState state)
    {
        _state = state;
    }

    public static WumpusRulesEngine CreateNew()
    {
        return new WumpusRulesEngine(HiddenGameState.CreateInitialState());
    }

    public static WumpusRulesEngine CreateFromInitialPlacement(InitialPlacement placement)
    {
        return new WumpusRulesEngine(HiddenGameState.FromInitialPlacement(placement));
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
        var currentView = _state.CreateStableTurnPlayerView();

        if (!currentView.Tunnels.Contains(destinationRoom))
        {
            return currentView;
        }

        _state = _state.MoveTo(destinationRoom);

        return _state.CreateArrivalPlayerView();
    }
}
