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

            RunGameLoop(input, output, engine, messageCatalog, playerView);
        }
    }

    private static void RunGameLoop(
        TextReader input,
        TextWriter output,
        IWumpusRulesEngine engine,
        IMessageCatalog messageCatalog,
        PlayerView playerView)
    {
        while (true)
        {
            playerView = RunTurnLoop(input, output, engine, messageCatalog, playerView);

            if (playerView.Prompt != PlayerPrompt.TerminalOutcome)
            {
                return;
            }

            output.Write(messageCatalog.Render(PlayerView.SameSetupChoice()));

            if (!TryReadSameSetupChoice(input, output, messageCatalog, out var useSameSetup))
            {
                return;
            }

            playerView = engine.ChooseSameSetupReplay(useSameSetup);
            output.Write(messageCatalog.Render(playerView));
        }
    }

    private static PlayerView RunTurnLoop(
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
                return playerView;
            }

            if (IsMoveAction(actionInput))
            {
                output.Write(messageCatalog.Render(PlayerView.MoveDestinationChoice()));

                if (!TryReadMoveDestination(
                    input,
                    output,
                    messageCatalog,
                    playerView,
                    out var destinationRoom))
                {
                    return playerView;
                }

                playerView = engine.MoveTo(destinationRoom);
                output.Write(messageCatalog.Render(playerView));
                continue;
            }

            if (IsShootAction(actionInput))
            {
                output.Write(messageCatalog.Render(PlayerView.ShootLengthChoice()));

                if (!TryReadShotPath(
                    input,
                    output,
                    messageCatalog,
                    out var path))
                {
                    return playerView;
                }

                playerView = engine.ShootArrow(path);
                output.Write(messageCatalog.Render(playerView));
                continue;
            }

            output.Write(messageCatalog.Render(PlayerView.ActionChoice()));
        }

        return playerView;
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

    private static bool IsShootAction(string input)
    {
        return input.Equals("S", StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryReadSameSetupChoice(
        TextReader input,
        TextWriter output,
        IMessageCatalog messageCatalog,
        out bool useSameSetup)
    {
        useSameSetup = false;

        while (true)
        {
            var sameSetupInput = input.ReadLine();

            if (sameSetupInput is null)
            {
                return false;
            }

            if (IsStartupInstructionsChoice(sameSetupInput, out useSameSetup))
            {
                return true;
            }

            output.Write(messageCatalog.Render(PlayerView.SameSetupChoice()));
        }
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

        return TryParseRoomNumber(input, out destinationRoom) &&
            playerView.Tunnels.Contains(destinationRoom);
    }

    private static bool TryReadShotPath(
        TextReader input,
        TextWriter output,
        IMessageCatalog messageCatalog,
        out IReadOnlyList<int> path)
    {
        path = Array.Empty<int>();

        if (!TryReadShotLength(input, output, messageCatalog, out var length))
        {
            return false;
        }

        var rooms = new List<int>();
        while (rooms.Count < length)
        {
            if (!TryReadShotRoom(input, output, messageCatalog, out var room))
            {
                return false;
            }

            rooms.Add(room);
        }

        path = rooms;
        return true;
    }

    private static bool TryReadShotLength(
        TextReader input,
        TextWriter output,
        IMessageCatalog messageCatalog,
        out int length)
    {
        length = 0;

        while (true)
        {
            var lengthInput = input.ReadLine();

            if (lengthInput is null)
            {
                return false;
            }

            if (TryParseShotLength(lengthInput, out length))
            {
                return true;
            }

            output.Write(messageCatalog.Render(PlayerView.ShootLengthChoice()));
        }
    }

    private static bool TryParseShotLength(string input, out int length)
    {
        return TryParsePlainInteger(input, out length) && length is >= 1 and <= 5;
    }

    private static bool TryReadShotRoom(
        TextReader input,
        TextWriter output,
        IMessageCatalog messageCatalog,
        out int room)
    {
        room = 0;

        while (true)
        {
            output.Write(messageCatalog.Render(PlayerView.ShootRoomChoice()));

            var roomInput = input.ReadLine();

            if (roomInput is null)
            {
                return false;
            }

            if (TryParseRoomNumber(roomInput, out room))
            {
                return true;
            }
        }
    }

    private static bool TryParseRoomNumber(string input, out int room)
    {
        return TryParsePlainInteger(input, out room) && OriginalCave.ContainsRoom(room);
    }

    private static bool TryParsePlainInteger(string input, out int value)
    {
        value = 0;

        return input.Length > 0 &&
            input.All(char.IsAsciiDigit) &&
            int.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out value);
    }
}
