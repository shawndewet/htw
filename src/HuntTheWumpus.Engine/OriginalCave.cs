namespace HuntTheWumpus.Engine;

public static class OriginalCave
{
    private static readonly IReadOnlyDictionary<int, IReadOnlyList<int>> TunnelsByRoom = new Dictionary<int, IReadOnlyList<int>>
    {
        [1] = Tunnels(2, 5, 8),
        [2] = Tunnels(1, 3, 10),
        [3] = Tunnels(2, 4, 12),
        [4] = Tunnels(3, 5, 14),
        [5] = Tunnels(1, 4, 6),
        [6] = Tunnels(5, 7, 15),
        [7] = Tunnels(6, 8, 17),
        [8] = Tunnels(1, 7, 9),
        [9] = Tunnels(8, 10, 18),
        [10] = Tunnels(2, 9, 11),
        [11] = Tunnels(10, 12, 19),
        [12] = Tunnels(3, 11, 13),
        [13] = Tunnels(12, 14, 20),
        [14] = Tunnels(4, 13, 15),
        [15] = Tunnels(6, 14, 16),
        [16] = Tunnels(15, 17, 20),
        [17] = Tunnels(7, 16, 18),
        [18] = Tunnels(9, 17, 19),
        [19] = Tunnels(11, 18, 20),
        [20] = Tunnels(13, 16, 19)
    };

    public static IReadOnlyList<int> Rooms { get; } = Array.AsReadOnly(Enumerable.Range(1, 20).ToArray());

    public static IReadOnlyList<int> TunnelsFrom(int room)
    {
        if (!TunnelsByRoom.TryGetValue(room, out var tunnels))
        {
            throw new ArgumentOutOfRangeException(nameof(room), room, "Room must be numbered 1 through 20.");
        }

        return tunnels;
    }

    public static bool ContainsRoom(int room)
    {
        return TunnelsByRoom.ContainsKey(room);
    }

    private static IReadOnlyList<int> Tunnels(params int[] rooms)
    {
        return Array.AsReadOnly(rooms);
    }
}
