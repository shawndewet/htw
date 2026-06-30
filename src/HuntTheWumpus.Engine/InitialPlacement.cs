namespace HuntTheWumpus.Engine;

public sealed record InitialPlacement
{
    public InitialPlacement(
        int PlayerRoom,
        int WumpusRoom,
        IReadOnlyList<int> PitRooms,
        IReadOnlyList<int> BatRooms)
    {
        ArgumentNullException.ThrowIfNull(PitRooms);
        ArgumentNullException.ThrowIfNull(BatRooms);

        var pitRooms = PitRooms.ToArray();
        var batRooms = BatRooms.ToArray();
        var allRooms = new[] { PlayerRoom, WumpusRoom }.Concat(pitRooms).Concat(batRooms).ToArray();

        if (pitRooms.Length != 2)
        {
            throw new ArgumentException("Initial placement must include exactly two pit rooms.", nameof(PitRooms));
        }

        if (batRooms.Length != 2)
        {
            throw new ArgumentException("Initial placement must include exactly two bat rooms.", nameof(BatRooms));
        }

        if (allRooms.Any(room => !OriginalCave.ContainsRoom(room)))
        {
            throw new ArgumentException("Initial placement rooms must be numbered 1 through 20.");
        }

        if (allRooms.Distinct().Count() != allRooms.Length)
        {
            throw new ArgumentException("Initial placement must use six distinct rooms.");
        }

        this.PlayerRoom = PlayerRoom;
        this.WumpusRoom = WumpusRoom;
        this.PitRooms = Array.AsReadOnly(pitRooms);
        this.BatRooms = Array.AsReadOnly(batRooms);
    }

    public int PlayerRoom { get; }

    public int WumpusRoom { get; }

    public IReadOnlyList<int> PitRooms { get; }

    public IReadOnlyList<int> BatRooms { get; }

    public static InitialPlacement CreateRandom(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        var rooms = OriginalCave.Rooms.OrderBy(_ => random.Next()).Take(6).ToArray();

        return new InitialPlacement(
            PlayerRoom: rooms[0],
            WumpusRoom: rooms[1],
            PitRooms: [rooms[2], rooms[3]],
            BatRooms: [rooms[4], rooms[5]]);
    }
}
