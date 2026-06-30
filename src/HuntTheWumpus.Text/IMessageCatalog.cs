using HuntTheWumpus.Engine;

namespace HuntTheWumpus.Text;

public interface IMessageCatalog
{
    string RenderPrompt(PlayerPrompt prompt);
}
