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
        return new WumpusRulesEngine(HiddenGameState.CreateBootstrapState());
    }

    public PlayerView Start()
    {
        return _state.CreateInitialPlayerView();
    }
}
