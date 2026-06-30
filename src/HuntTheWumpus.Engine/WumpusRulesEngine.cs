namespace HuntTheWumpus.Engine;

public sealed class WumpusRulesEngine : IWumpusRulesEngine
{
    private readonly HiddenGameState _state;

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
}
