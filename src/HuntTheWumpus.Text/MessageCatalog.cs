using HuntTheWumpus.Engine;

namespace HuntTheWumpus.Text;

public sealed class MessageCatalog : IMessageCatalog
{
    public static MessageCatalog Default { get; } = new();

    private MessageCatalog()
    {
    }

    public string RenderPrompt(PlayerPrompt prompt)
    {
        return prompt switch
        {
            PlayerPrompt.StartupInstructionsChoice => "INSTRUCTIONS (Y-N)?",
            _ => throw new ArgumentOutOfRangeException(nameof(prompt), prompt, "Unsupported player prompt.")
        };
    }
}
