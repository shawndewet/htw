namespace HuntTheWumpus.Engine;

internal sealed class HiddenGameStateBuilder
{
    private int _playerRoom = 1;
    private int _wumpusRoom = 20;
    private IReadOnlyList<int> _pitRooms = Array.AsReadOnly(new[] { 6, 7 });
    private IReadOnlyList<int> _batRooms = Array.AsReadOnly(new[] { 4, 9 });
    private int _arrowsRemaining = 5;
    private TerminalOutcomeReason? _terminalReason;

    private HiddenGameStateBuilder()
    {
    }

    public static HiddenGameStateBuilder Create()
    {
        return new HiddenGameStateBuilder();
    }

    public HiddenGameStateBuilder WithPlayerRoom(int playerRoom)
    {
        _playerRoom = playerRoom;
        return this;
    }

    public HiddenGameStateBuilder WithWumpusRoom(int wumpusRoom)
    {
        _wumpusRoom = wumpusRoom;
        return this;
    }

    public HiddenGameStateBuilder WithPitRooms(params int[] pitRooms)
    {
        ArgumentNullException.ThrowIfNull(pitRooms);

        _pitRooms = Array.AsReadOnly(pitRooms.ToArray());
        return this;
    }

    public HiddenGameStateBuilder WithBatRooms(params int[] batRooms)
    {
        ArgumentNullException.ThrowIfNull(batRooms);

        _batRooms = Array.AsReadOnly(batRooms.ToArray());
        return this;
    }

    public HiddenGameStateBuilder WithArrowsRemaining(int arrowsRemaining)
    {
        _arrowsRemaining = arrowsRemaining;
        return this;
    }

    public HiddenGameStateBuilder WithTerminalOutcome(TerminalOutcomeReason reason)
    {
        _terminalReason = reason;
        return this;
    }

    public HiddenGameState BuildValid()
    {
        var state = BuildUnchecked();
        state.ThrowIfInvariantViolation();
        return state;
    }

    public HiddenGameState BuildUnchecked()
    {
        return new HiddenGameState(
            _playerRoom,
            _wumpusRoom,
            _pitRooms,
            _batRooms,
            _arrowsRemaining,
            _terminalReason);
    }
}
