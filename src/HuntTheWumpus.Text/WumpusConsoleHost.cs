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

        var playerView = engine.Start();
        output.Write(messageCatalog.RenderPrompt(playerView.Prompt));
    }
}
