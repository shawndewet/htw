namespace HuntTheWumpus.Engine;

internal sealed record HiddenGameState(
    int PlayerRoom,
    int WumpusRoom,
    IReadOnlyList<int> PitRooms,
    IReadOnlyList<int> BatRooms,
    int ArrowsRemaining)
{
    public static HiddenGameState CreateBootstrapState()
    {
        return new HiddenGameState(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [3, 4],
            BatRooms: [5, 6],
            ArrowsRemaining: 5);
    }

    public PlayerView CreateInitialPlayerView()
    {
        return new PlayerView(PlayerPrompt.StartupInstructionsChoice);
    }
}
