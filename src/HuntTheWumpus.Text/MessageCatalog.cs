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
    private const string SameSetupPrompt = "SAME SET UP (Y-N)?";
    private const string ShootLengthPrompt = "NO. OF ROOMS(1-5)?";
    private const string ShootRoomPrompt = "ROOM #?";
    private const string BatSnatchEvent = "ZAP -- SUPER BAT SNATCH! ELSEWHEREVILLE FOR YOU!";
    private const string PitLossCause = "YYYIIIIEEEE . . . FELL IN PIT";
    private const string WumpusEatenCause = "IT EATS YOU WHOLE!";
    private const string WumpusKillCause = "AHA! YOU GOT THE WUMPUS!";
    private const string SelfShotCause = "You shot yourself!";
    private const string ArrowExhaustionCause = "You ran out of arrows.";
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
            PlayerPrompt.SameSetupChoice => SameSetupPrompt + Environment.NewLine,
            PlayerPrompt.ShootLengthChoice => ShootLengthPrompt + Environment.NewLine,
            PlayerPrompt.ShootRoomChoice => ShootRoomPrompt + Environment.NewLine,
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
        lines.AddRange(playerView.TurnEvents.Select(RenderTurnEvent));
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
        var terminalLines = playerView.TerminalOutcomeReason switch
        {
            TerminalOutcomeReason.FallenInPit => new[] { PitLossCause, LossTaunt },
            TerminalOutcomeReason.WumpusEaten => new[] { WumpusEatenCause, LossTaunt },
            TerminalOutcomeReason.KilledWumpus => new[] { WumpusKillCause },
            TerminalOutcomeReason.SelfShot => new[] { SelfShotCause, LossTaunt },
            TerminalOutcomeReason.ArrowExhaustion => new[] { ArrowExhaustionCause, LossTaunt },
            _ => throw new ArgumentOutOfRangeException(
                nameof(playerView),
                playerView.TerminalOutcomeReason,
                "Unsupported terminal outcome.")
        };

        return string.Join(
            Environment.NewLine,
            playerView.TurnEvents.Select(RenderTurnEvent).Concat(terminalLines)) + Environment.NewLine;
    }

    private static string RenderTurnEvent(TurnEvent turnEvent)
    {
        return turnEvent switch
        {
            TurnEvent.BatSnatch => BatSnatchEvent,
            _ => throw new ArgumentOutOfRangeException(nameof(turnEvent), turnEvent, "Unsupported turn event.")
        };
    }
}
