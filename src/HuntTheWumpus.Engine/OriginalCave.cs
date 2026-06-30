namespace HuntTheWumpus.Engine;

public static class OriginalCave
{
    private static readonly IReadOnlyDictionary<int, int[]> TunnelsByRoom = new Dictionary<int, int[]>
    {
        [1] = [2, 5, 8],
        [2] = [1, 3, 10],
        [3] = [2, 4, 12],
        [4] = [3, 5, 14],
        [5] = [1, 4, 6],
        [6] = [5, 7, 15],
        [7] = [6, 8, 17],
        [8] = [1, 7, 9],
        [9] = [8, 10, 18],
        [10] = [2, 9, 11],
        [11] = [10, 12, 19],
        [12] = [3, 11, 13],
        [13] = [12, 14, 20],
        [14] = [4, 13, 15],
        [15] = [6, 14, 16],
        [16] = [15, 17, 20],
        [17] = [7, 16, 18],
        [18] = [9, 17, 19],
        [19] = [11, 18, 20],
        [20] = [13, 16, 19]
    };

    public static IReadOnlyList<int> Rooms { get; } = Array.AsReadOnly(Enumerable.Range(1, 20).ToArray());

    public static IReadOnlyList<int> TunnelsFrom(int room)
    {
        if (!TunnelsByRoom.TryGetValue(room, out var tunnels))
        {
            throw new ArgumentOutOfRangeException(nameof(room), room, "Room must be numbered 1 through 20.");
        }

        return Array.AsReadOnly(tunnels);
    }

    public static bool ContainsRoom(int room)
    {
        return TunnelsByRoom.ContainsKey(room);
    }
}
