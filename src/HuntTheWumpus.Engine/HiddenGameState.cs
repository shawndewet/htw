namespace HuntTheWumpus.Engine;

internal sealed record HiddenGameState(
    int PlayerRoom,
    int WumpusRoom,
    IReadOnlyList<int> PitRooms,
    IReadOnlyList<int> BatRooms,
    int ArrowsRemaining)
{
    private const int StartingPlayerRoom = 1;
    private const int StartingWumpusRoom = 2;
    private const int StartingFirstPitRoom = 3;
    private const int StartingSecondPitRoom = 4;
    private const int StartingFirstBatRoom = 5;
    private const int StartingSecondBatRoom = 6;
    private const int StartingArrowCount = 5;

    public static HiddenGameState CreateInitialState()
    {
        return new HiddenGameState(
            PlayerRoom: StartingPlayerRoom,
            WumpusRoom: StartingWumpusRoom,
            PitRooms: [StartingFirstPitRoom, StartingSecondPitRoom],
            BatRooms: [StartingFirstBatRoom, StartingSecondBatRoom],
            ArrowsRemaining: StartingArrowCount);
    }

    public PlayerView CreateInitialPlayerView()
    {
        return new PlayerView(PlayerPrompt.StartupInstructionsChoice);
    }
}
