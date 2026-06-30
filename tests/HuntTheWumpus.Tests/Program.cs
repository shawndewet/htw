using HuntTheWumpus.Engine;
using HuntTheWumpus.Text;

var tests = new TextSessionTracerTests();
tests.StartupPromptIsObservableThroughScriptedSession();
tests.TextHostUsesRulesEnginePlayerViewAndMessageCatalog();
tests.OriginalCaveUsesCanonicalRoomGraph();
tests.InitialPlacementRequiresSixDistinctRooms();
tests.StableTurnRendersOriginalCaveViewAfterStartupChoice();

Console.WriteLine("All tests passed.");

internal sealed class TextSessionTracerTests
{
    private const string StartupInstructionsPrompt = "INSTRUCTIONS (Y-N)?";
    private static readonly string StableTurnTranscript = string.Join(
        Environment.NewLine,
        "I SMELL A WUMPUS",
        "BATS NEARBY",
        "I FEEL A DRAFT",
        "YOU ARE IN ROOM 1",
        "TUNNELS LEAD TO 2 5 8",
        "ARROWS: 5",
        "SHOOT OR MOVE (S-M)?",
        string.Empty);

    private static readonly string[] HiddenStateLabels =
    [
        "PLAYER ROOM",
        "WUMPUS ROOM",
        "PIT ROOM",
        "PIT ROOMS",
        "BAT ROOM",
        "BAT ROOMS",
        "ARROW PATH"
    ];

    public void StartupPromptIsObservableThroughScriptedSession()
    {
        var transcript = ScriptedTextSession.Run("");

        AssertEqual(StartupInstructionsPrompt, transcript);

        foreach (var hiddenStateLabel in HiddenStateLabels)
        {
            AssertDoesNotContain(hiddenStateLabel, transcript);
        }
    }

    public void TextHostUsesRulesEnginePlayerViewAndMessageCatalog()
    {
        var playerViewToReturn = PlayerView.StartupInstructionsChoice();
        var engine = new RecordingRulesEngine(playerViewToReturn);
        var messageCatalog = new RecordingMessageCatalog("SCRIPTED PROMPT");

        var transcript = ScriptedTextSession.Run("", engine, messageCatalog);

        AssertEqual("SCRIPTED PROMPT", transcript);
        AssertTrue(engine.WasStarted, "Expected text host to request the player view from the rules engine.");
        AssertEqual(PlayerPrompt.StartupInstructionsChoice, messageCatalog.LastRenderedView?.Prompt);
    }

    public void OriginalCaveUsesCanonicalRoomGraph()
    {
        AssertSequenceEqual([1, 2, 3, 4, 5, 6, 7, 8, 9, 10], OriginalCave.Rooms.Take(10));
        AssertSequenceEqual([11, 12, 13, 14, 15, 16, 17, 18, 19, 20], OriginalCave.Rooms.Skip(10));
        AssertSequenceEqual([2, 5, 8], OriginalCave.TunnelsFrom(1));
        AssertSequenceEqual([13, 16, 19], OriginalCave.TunnelsFrom(20));

        foreach (var room in OriginalCave.Rooms)
        {
            var tunnels = OriginalCave.TunnelsFrom(room);
            AssertEqual(3, tunnels.Count);

            foreach (var tunnel in tunnels)
            {
                AssertTrue(
                    OriginalCave.TunnelsFrom(tunnel).Contains(room),
                    $"Expected room {room} and room {tunnel} to be reciprocally connected.");
            }
        }
    }

    public void InitialPlacementRequiresSixDistinctRooms()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [3, 4],
            BatRooms: [5, 6]);

        AssertEqual(1, placement.PlayerRoom);
        AssertEqual(2, placement.WumpusRoom);
        AssertSequenceEqual([3, 4], placement.PitRooms);
        AssertSequenceEqual([5, 6], placement.BatRooms);

        AssertThrows<ArgumentException>(
            () => new InitialPlacement(
                PlayerRoom: 1,
                WumpusRoom: 2,
                PitRooms: [3, 4],
                BatRooms: [5, 1]));
    }

    public void StableTurnRendersOriginalCaveViewAfterStartupChoice()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [5, 3],
            BatRooms: [8, 6]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);

        var transcript = ScriptedTextSession.Run($"N{Environment.NewLine}", engine, MessageCatalog.Default);

        AssertEqual($"{StartupInstructionsPrompt}{StableTurnTranscript}", transcript);

        foreach (var hiddenStateLabel in HiddenStateLabels)
        {
            AssertDoesNotContain(hiddenStateLabel, transcript);
        }
    }

    private static void AssertEqual<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException(
                $"Expected '{expected}', but got '{actual}'.");
        }
    }

    private static void AssertTrue(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void AssertSequenceEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual)
    {
        var expectedValues = expected.ToArray();
        var actualValues = actual.ToArray();

        if (!expectedValues.SequenceEqual(actualValues))
        {
            throw new InvalidOperationException(
                $"Expected '{string.Join(", ", expectedValues)}', but got '{string.Join(", ", actualValues)}'.");
        }
    }

    private static void AssertThrows<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"Expected {typeof(TException).Name} to be thrown.");
    }

    private static void AssertDoesNotContain(string unexpected, string actual)
    {
        if (actual.Contains(unexpected, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Expected transcript not to contain '{unexpected}', but got:{Environment.NewLine}{actual}");
        }
    }
}

internal static class ScriptedTextSession
{
    public static string Run(string input)
    {
        return Run(input, WumpusRulesEngine.CreateNew(), MessageCatalog.Default);
    }

    public static string Run(
        string input,
        IWumpusRulesEngine engine,
        IMessageCatalog messageCatalog)
    {
        using var reader = new StringReader(input);
        using var writer = new StringWriter();

        WumpusConsoleHost.Run(reader, writer, engine, messageCatalog);

        return writer.ToString();
    }
}

internal sealed class RecordingRulesEngine(PlayerView playerViewToReturn) : IWumpusRulesEngine
{
    public bool WasStarted { get; private set; }
    public bool WasInstructionChoiceApplied { get; private set; }

    public PlayerView Start()
    {
        WasStarted = true;
        return playerViewToReturn;
    }

    public PlayerView ChooseStartupInstructions(bool showInstructions)
    {
        WasInstructionChoiceApplied = true;
        return playerViewToReturn;
    }
}

internal sealed class RecordingMessageCatalog(string renderedPromptToReturn) : IMessageCatalog
{
    public PlayerView? LastRenderedView { get; private set; }

    public string Render(PlayerView playerView)
    {
        LastRenderedView = playerView;
        return renderedPromptToReturn;
    }
}
