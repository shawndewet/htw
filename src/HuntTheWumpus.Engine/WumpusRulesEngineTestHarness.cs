namespace HuntTheWumpus.Engine;

internal static class WumpusRulesEngineTestHarness
{
    public static WumpusRulesEngine CreateEngine(HiddenGameState state, Random random)
    {
        return new WumpusRulesEngine(state, random);
    }

    public static HiddenGameState InspectHiddenState(WumpusRulesEngine engine)
    {
        ArgumentNullException.ThrowIfNull(engine);

        return engine.InspectHiddenState();
    }

    public static void ValidateInvariants(HiddenGameState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        state.ThrowIfInvariantViolation();
    }
}
