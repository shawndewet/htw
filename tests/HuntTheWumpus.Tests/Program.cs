using HuntTheWumpus.Text;

var tests = new TextSessionTracerTests();
tests.StartupPromptIsObservableThroughScriptedSession();

Console.WriteLine("All tests passed.");

internal sealed class TextSessionTracerTests
{
    private const string StartupInstructionsPrompt = "INSTRUCTIONS (Y-N)?";

    private static readonly string[] HiddenStateLabels =
    [
        "WUMPUS ROOM",
        "PIT ROOM",
        "BAT ROOM"
    ];

    public void StartupPromptIsObservableThroughScriptedSession()
    {
        var transcript = ScriptedTextSession.Run("");

        AssertContains(StartupInstructionsPrompt, transcript);

        foreach (var hiddenStateLabel in HiddenStateLabels)
        {
            AssertDoesNotContain(hiddenStateLabel, transcript);
        }
    }

    private static void AssertContains(string expected, string actual)
    {
        if (!actual.Contains(expected, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Expected transcript to contain '{expected}', but got:{Environment.NewLine}{actual}");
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
        using var reader = new StringReader(input);
        using var writer = new StringWriter();

        WumpusConsoleHost.Run(reader, writer);

        return writer.ToString();
    }
}
