namespace HuntTheWumpus.Engine;

public interface IWumpusRulesEngine
{
    PlayerView Start();

    PlayerView ChooseStartupInstructions(bool showInstructions);

    PlayerView MoveTo(int destinationRoom);
}
