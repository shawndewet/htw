namespace HuntTheWumpus.Engine;

public interface IWumpusRulesEngine
{
    PlayerView Start();

    PlayerView ChooseStartupInstructions(bool showInstructions);

    PlayerView ChooseSameSetupReplay(bool useSameSetup);

    PlayerView MoveTo(int destinationRoom);

    PlayerView ShootArrow(IReadOnlyList<int> path);
}
