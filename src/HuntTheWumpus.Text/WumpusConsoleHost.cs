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
        IMessageCatalog messages)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(messages);

        var initialView = engine.Start();
        output.Write(messages.RenderPrompt(initialView.Prompt));
    }
}
