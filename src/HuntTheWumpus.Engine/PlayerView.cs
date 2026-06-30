namespace HuntTheWumpus.Engine;

public sealed record PlayerView(PlayerPrompt Prompt);

public enum PlayerPrompt
{
    StartupInstructionsChoice
}
