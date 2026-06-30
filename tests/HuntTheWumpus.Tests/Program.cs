using HuntTheWumpus.Engine;
using HuntTheWumpus.Text;

var tests = new TextSessionTracerTests();
tests.StartupPromptIsObservableThroughScriptedSession();
tests.TextHostUsesRulesEnginePlayerViewAndMessageCatalog();

Console.WriteLine("All tests passed.");

internal sealed class TextSessionTracerTests
{
    private const string StartupInstructionsPrompt = "INSTRUCTIONS (Y-N)?";

    private static readonly string[] HiddenStateLabels =
    [
        "PLAYER ROOM",
        "WUMPUS ROOM",
        "PIT ROOM",
        "BAT ROOM",
        "ARROWS REMAINING"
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
        var engine = new RecordingRulesEngine(new PlayerView(PlayerPrompt.StartupInstructionsChoice));
        var messageCatalog = new RecordingMessageCatalog("SCRIPTED PROMPT");

        var transcript = ScriptedTextSession.Run("", engine, messageCatalog);

        AssertEqual("SCRIPTED PROMPT", transcript);
        AssertTrue(engine.StartWasCalled, "Expected text host to request the player view from the rules engine.");
        AssertEqual(PlayerPrompt.StartupInstructionsChoice, messageCatalog.RenderedPrompt);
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

internal sealed class RecordingRulesEngine(PlayerView playerView) : IWumpusRulesEngine
{
    public bool StartWasCalled { get; private set; }

    public PlayerView Start()
    {
        StartWasCalled = true;
        return playerView;
    }
}

internal sealed class RecordingMessageCatalog(string renderedPrompt) : IMessageCatalog
{
    public PlayerPrompt? RenderedPrompt { get; private set; }

    public string RenderPrompt(PlayerPrompt prompt)
    {
        RenderedPrompt = prompt;
        return renderedPrompt;
    }
}
