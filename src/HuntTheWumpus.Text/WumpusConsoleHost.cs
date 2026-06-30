using System.Globalization;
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
            var playerView = engine.ChooseStartupInstructions(showInstructions);
            output.Write(messageCatalog.Render(playerView));

            RunTurnLoop(input, output, engine, messageCatalog, playerView);
        }
    }

    private static void RunTurnLoop(
        TextReader input,
        TextWriter output,
        IWumpusRulesEngine engine,
        IMessageCatalog messageCatalog,
        PlayerView playerView)
    {
        while (playerView.Prompt == PlayerPrompt.StableTurn)
        {
            var actionInput = input.ReadLine();

            if (actionInput is null)
            {
                return;
            }

            if (!IsMoveAction(actionInput))
            {
                output.Write(messageCatalog.Render(PlayerView.ActionChoice()));
                continue;
            }

            output.Write(messageCatalog.Render(PlayerView.MoveDestinationChoice()));

            if (!TryReadMoveDestination(
                input,
                output,
                messageCatalog,
                playerView,
                out var destinationRoom))
            {
                return;
            }

            playerView = engine.MoveTo(destinationRoom);
            output.Write(messageCatalog.Render(playerView));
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

    private static bool IsMoveAction(string input)
    {
        return input.Equals("M", StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryReadMoveDestination(
        TextReader input,
        TextWriter output,
        IMessageCatalog messageCatalog,
        PlayerView playerView,
        out int destinationRoom)
    {
        destinationRoom = 0;

        while (true)
        {
            var destinationInput = input.ReadLine();

            if (destinationInput is null)
            {
                return false;
            }

            if (TryParseMoveDestination(destinationInput, playerView, out destinationRoom))
            {
                return true;
            }

            output.Write(messageCatalog.Render(PlayerView.MoveDestinationChoice()));
        }
    }

    private static bool TryParseMoveDestination(string input, PlayerView playerView, out int destinationRoom)
    {
        destinationRoom = 0;

        if (input.Length == 0 ||
            input.Any(character => !char.IsAsciiDigit(character)) ||
            !int.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out destinationRoom))
        {
            return false;
        }

        return playerView.Tunnels.Contains(destinationRoom);
    }
}
