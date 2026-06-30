using HuntTheWumpus.Engine;

namespace HuntTheWumpus.Text;

public static class WumpusConsoleHost
{
    public static void Run(TextReader input, TextWriter output)
    {
        Run(input, output, WumpusRulesEngine.CreateNew(), MessageCatalog.Default);
    }

    public static void Run(
        TextReader input,
        TextWriter output,
        IWumpusRulesEngine engine,
        IMessageCatalog messageCatalog)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(messageCatalog);

        var startupView = engine.Start();
        output.Write(messageCatalog.Render(startupView));

        var startupChoice = input.ReadLine();

        if (startupChoice is null)
        {
            return;
        }

        if (IsStartupInstructionsChoice(startupChoice, out var showInstructions))
        {
            output.Write(messageCatalog.Render(engine.ChooseStartupInstructions(showInstructions)));
        }
    }

    private static bool IsStartupInstructionsChoice(string input, out bool showInstructions)
    {
        showInstructions = false;

        if (input.Equals("Y", StringComparison.OrdinalIgnoreCase))
        {
            showInstructions = true;
            return true;
        }

        if (input.Equals("N", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }
}
