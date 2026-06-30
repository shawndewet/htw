using HuntTheWumpus.Engine;

namespace HuntTheWumpus.Text;

public sealed class MessageCatalog : IMessageCatalog
{
    private const string StartupInstructionsChoicePrompt = "INSTRUCTIONS (Y-N)?";

    public static MessageCatalog Default { get; } = new();

    private MessageCatalog()
    {
    }

    public string RenderPrompt(PlayerPrompt prompt)
    {
        return prompt switch
        {
            PlayerPrompt.StartupInstructionsChoice => StartupInstructionsChoicePrompt,
            _ => throw new ArgumentOutOfRangeException(nameof(prompt), prompt, "Unsupported player prompt.")
        };
    }
}
