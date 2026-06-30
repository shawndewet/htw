using HuntTheWumpus.Engine;

namespace HuntTheWumpus.Text;

public sealed class MessageCatalog : IMessageCatalog
{
    private const string StartupInstructionsChoicePrompt = "INSTRUCTIONS (Y-N)?";
    private const string WumpusWarning = "I SMELL A WUMPUS";
    private const string BatsWarning = "BATS NEARBY";
    private const string PitWarning = "I FEEL A DRAFT";
    private const string ActionPrompt = "SHOOT OR MOVE (S-M)?";
    private const string MoveDestinationPrompt = "WHERE TO?";
    private const string PitLossCause = "YYYIIIIEEEE . . . FELL IN PIT";
    private const string LossTaunt = "HA HA HA - YOU LOSE!";

    public static MessageCatalog Default { get; } = new();

    private MessageCatalog()
    {
    }

    public string Render(PlayerView playerView)
    {
        ArgumentNullException.ThrowIfNull(playerView);

        return playerView.Prompt switch
        {
            PlayerPrompt.StartupInstructionsChoice => StartupInstructionsChoicePrompt,
            PlayerPrompt.StableTurn => RenderStableTurn(playerView),
            PlayerPrompt.ActionChoice => ActionPrompt + Environment.NewLine,
            PlayerPrompt.MoveDestinationChoice => MoveDestinationPrompt + Environment.NewLine,
            PlayerPrompt.TerminalOutcome => RenderTerminalOutcome(playerView),
            _ => throw new ArgumentOutOfRangeException(nameof(playerView), playerView.Prompt, "Unsupported player prompt.")
        };
    }

    private static string RenderStableTurn(PlayerView playerView)
    {
        if (playerView.CurrentRoom is not { } currentRoom ||
            playerView.ArrowsRemaining is not { } arrowsRemaining)
        {
            throw new ArgumentException("Stable-turn player views must include room and arrow details.", nameof(playerView));
        }

        var lines = new List<string>();
        lines.AddRange(playerView.Warnings.Select(RenderWarning));
        lines.Add($"YOU ARE IN ROOM {currentRoom}");
        lines.Add($"TUNNELS LEAD TO {string.Join(' ', playerView.Tunnels)}");
        lines.Add($"ARROWS: {arrowsRemaining}");
        lines.Add(ActionPrompt);

        return string.Join(Environment.NewLine, lines) + Environment.NewLine;
    }

    private static string RenderWarning(HazardWarning warning)
    {
        return warning switch
        {
            HazardWarning.Wumpus => WumpusWarning,
            HazardWarning.Bats => BatsWarning,
            HazardWarning.Pit => PitWarning,
            _ => throw new ArgumentOutOfRangeException(nameof(warning), warning, "Unsupported hazard warning.")
        };
    }

    private static string RenderTerminalOutcome(PlayerView playerView)
    {
        return playerView.TerminalOutcomeReason switch
        {
            TerminalOutcomeReason.FallenInPit => PitLossCause + Environment.NewLine + LossTaunt + Environment.NewLine,
            _ => throw new ArgumentOutOfRangeException(
                nameof(playerView),
                playerView.TerminalOutcomeReason,
                "Unsupported terminal outcome.")
        };
    }
}
