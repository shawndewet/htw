using HuntTheWumpus.Engine;

namespace HuntTheWumpus.Text;

public interface IMessageCatalog
{
    string Render(PlayerView playerView);
}
