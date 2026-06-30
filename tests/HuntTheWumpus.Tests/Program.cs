using HuntTheWumpus.Engine;
using HuntTheWumpus.Text;

var tests = new TextSessionTracerTests();
tests.StartupPromptIsObservableThroughScriptedSession();
tests.TextHostUsesRulesEnginePlayerViewAndMessageCatalog();
tests.OriginalCaveUsesCanonicalRoomGraph();
tests.OriginalCavePreservesEveryCanonicalTunnelList();
tests.InitialPlacementRequiresSixDistinctRooms();
tests.InitialPlacementAllowsHazardsAdjacentToPlayer();
tests.PublicConstructionDeterministicSetupAndInspectionHelpers();
tests.DeveloperBuildersCreateExplicitValidAndUncheckedStates();
tests.InvariantChecksCatchDefensiveStateFailures();
tests.InvariantChecksRunAfterAcceptedCommands();
tests.CommandsAgainstTerminalGamesThrow();
tests.InvalidCommandsStillReturnStructuredResults();
tests.StableTurnRendersOriginalCaveViewAfterStartupChoice();
tests.StableTurnDeduplicatesAndOrdersAdjacentHazardWarnings();
tests.ActionPromptRejectsInvalidCommandsBeforeAcceptingMove();
tests.MovePromptRejectsInvalidDestinationsBeforeMoving();
tests.MovingIntoPitEndsWithPitLoss();
tests.MovingIntoBatRoomDropsPlayerInStableRoom();
tests.BatTransportIntoPitEndsWithPitLoss();
tests.BatTransportCanLoopThroughBatRoomsUntilStable();
tests.MovingIntoWumpusRoomLosesWhenWumpusStaysPut();
tests.MovingIntoWumpusRoomSurvivesWhenWumpusMovesAway();
tests.BatTransportIntoWumpusRoomLosesWhenWumpusStaysPut();
tests.ShootingArrowThroughWumpusRoomWinsImmediately();
tests.ShotPromptRejectsInvalidLengthAndRoomInputsBeforeFiring();
tests.ArrowCanHitPlayerOnlyAfterLaunch();
tests.SelfShotShortCircuitsBeforeLaterWumpusHit();
tests.InvalidArrowSegmentCanRandomlyBacktrackIntoPlayer();
tests.LowercaseShootAndRepeatedRoomsAreAccepted();
tests.NonTerminalArrowDeviationRemainsHidden();
tests.MissedShotWakesWumpusAndSpendsOneArrow();
tests.FinalMissAfterWumpusWakeEndsWithArrowExhaustion();
tests.FinalMissWakeCanEndWithWumpusEatenBeforeArrowExhaustion();
tests.SameSetupReplayRestoresInitialPlacementAndRunStateAfterTerminalOutcome();
tests.SameSetupReplayRestoresInitialPlacementAfterLoss();
tests.FreshSetupReplayRejectsInvalidAnswersBeforeStartingNewPlacement();
tests.MessageCatalogPreservesCanonicalSpecPhrases();
tests.ModernFallbackMessagesAreLimitedToUnspecifiedHistoricalPhrases();
tests.PlayerViewDoesNotExposeHiddenStateOrSpatialHints();

Console.WriteLine("All tests passed.");

internal sealed class TextSessionTracerTests
{
    private const string StartupInstructionsPrompt = "INSTRUCTIONS (Y-N)?";
    private const string BatSnatchEvent = "ZAP -- SUPER BAT SNATCH! ELSEWHEREVILLE FOR YOU!";
    private const string PitLossCause = "YYYIIIIEEEE . . . FELL IN PIT";
    private const string WumpusEatenCause = "IT EATS YOU WHOLE!";
    private const string WumpusKillCause = "AHA! YOU GOT THE WUMPUS!";
    private const string SelfShotCause = "You shot yourself!";
    private const string ArrowExhaustionCause = "You ran out of arrows.";
    private const string LossTaunt = "HA HA HA - YOU LOSE!";
    private const string SameSetupPrompt = "SAME SET UP (Y-N)?";
    private const string WumpusWarning = "I SMELL A WUMPUS";
    private const string BatsWarning = "BATS NEARBY";
    private const string PitWarning = "I FEEL A DRAFT";

    private static readonly IReadOnlyDictionary<int, int[]> CanonicalTunnelsByRoom = new Dictionary<int, int[]>
    {
        [1] = [2, 5, 8],
        [2] = [1, 3, 10],
        [3] = [2, 4, 12],
        [4] = [3, 5, 14],
        [5] = [1, 4, 6],
        [6] = [5, 7, 15],
        [7] = [6, 8, 17],
        [8] = [1, 7, 9],
        [9] = [8, 10, 18],
        [10] = [2, 9, 11],
        [11] = [10, 12, 19],
        [12] = [3, 11, 13],
        [13] = [12, 14, 20],
        [14] = [4, 13, 15],
        [15] = [6, 14, 16],
        [16] = [15, 17, 20],
        [17] = [7, 16, 18],
        [18] = [9, 17, 19],
        [19] = [11, 18, 20],
        [20] = [13, 16, 19]
    };

    private static readonly string StableTurnTranscript = CreateStableTurnTranscript(
        "I SMELL A WUMPUS",
        "BATS NEARBY",
        "I FEEL A DRAFT");

    private static readonly string[] HiddenStateLabels =
    [
        "PLAYER ROOM",
        "WUMPUS ROOM",
        "PIT ROOM",
        "PIT ROOMS",
        "BAT ROOM",
        "BAT ROOMS",
        "ARROW PATH"
    ];

    private static readonly string[] HiddenOrSpatialPlayerViewProperties =
    [
        "WumpusRoom",
        "WumpusDestination",
        "WumpusMoved",
        "PitRooms",
        "BatRooms",
        "BatDropRoom",
        "ArrowPath",
        "GraphicalMap",
        "Coordinates",
        "CompassDirection",
        "RoomName"
    ];

    public void StartupPromptIsObservableThroughScriptedSession()
    {
        var transcript = ScriptedTextSession.Run("");

        AssertEqual(StartupInstructionsPrompt, transcript);

        foreach (var hiddenStateLabel in HiddenStateLabels)
        {
            AssertDoesNotContain(hiddenStateLabel, transcript);
        }
    }

    public void TextHostUsesRulesEnginePlayerViewAndMessageCatalog()
    {
        var playerViewToReturn = PlayerView.StartupInstructionsChoice();
        var engine = new RecordingRulesEngine(playerViewToReturn);
        var messageCatalog = new RecordingMessageCatalog("SCRIPTED PROMPT");

        var transcript = ScriptedTextSession.Run("", engine, messageCatalog);

        AssertEqual("SCRIPTED PROMPT", transcript);
        AssertTrue(engine.WasStarted, "Expected text host to request the player view from the rules engine.");
        AssertEqual(PlayerPrompt.StartupInstructionsChoice, messageCatalog.LastRenderedView?.Prompt);
    }

    public void OriginalCaveUsesCanonicalRoomGraph()
    {
        AssertSequenceEqual([1, 2, 3, 4, 5, 6, 7, 8, 9, 10], OriginalCave.Rooms.Take(10));
        AssertSequenceEqual([11, 12, 13, 14, 15, 16, 17, 18, 19, 20], OriginalCave.Rooms.Skip(10));
        AssertSequenceEqual([2, 5, 8], OriginalCave.TunnelsFrom(1));
        AssertSequenceEqual([13, 16, 19], OriginalCave.TunnelsFrom(20));

        foreach (var room in OriginalCave.Rooms)
        {
            var tunnels = OriginalCave.TunnelsFrom(room);
            AssertEqual(3, tunnels.Count);

            foreach (var tunnel in tunnels)
            {
                AssertTrue(
                    OriginalCave.TunnelsFrom(tunnel).Contains(room),
                    $"Expected room {room} and room {tunnel} to be reciprocally connected.");
            }
        }
    }

    public void OriginalCavePreservesEveryCanonicalTunnelList()
    {
        foreach (var (room, tunnels) in CanonicalTunnelsByRoom)
        {
            AssertSequenceEqual(tunnels, OriginalCave.TunnelsFrom(room));
        }
    }

    public void InitialPlacementRequiresSixDistinctRooms()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [3, 4],
            BatRooms: [5, 6]);

        AssertEqual(1, placement.PlayerRoom);
        AssertEqual(2, placement.WumpusRoom);
        AssertSequenceEqual([3, 4], placement.PitRooms);
        AssertSequenceEqual([5, 6], placement.BatRooms);

        AssertThrows<ArgumentException>(
            () => new InitialPlacement(
                PlayerRoom: 1,
                WumpusRoom: 2,
                PitRooms: [3, 4],
                BatRooms: [5, 1]));
    }

    public void InitialPlacementAllowsHazardsAdjacentToPlayer()
    {
        var placement = CreatePlacementWithHazardsAdjacentToPlayer();

        AssertEqual(1, placement.PlayerRoom);
        AssertEqual(2, placement.WumpusRoom);
        AssertSequenceEqual([5, 8], placement.PitRooms);
        AssertSequenceEqual([3, 4], placement.BatRooms);
    }

    public void PublicConstructionDeterministicSetupAndInspectionHelpers()
    {
        var engine = WumpusRulesEngine.CreateNew(
            new ScriptedRandom(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20));

        var hiddenState = WumpusRulesEngineTestHarness.InspectHiddenState(engine);

        AssertEqual(1, hiddenState.PlayerRoom);
        AssertEqual(2, hiddenState.WumpusRoom);
        AssertSequenceEqual([3, 4], hiddenState.PitRooms);
        AssertSequenceEqual([5, 6], hiddenState.BatRooms);
        AssertEqual(5, hiddenState.ArrowsRemaining);
    }

    public void DeveloperBuildersCreateExplicitValidAndUncheckedStates()
    {
        var explicitState = HiddenGameStateBuilder.Create()
            .WithPlayerRoom(5)
            .WithWumpusRoom(20)
            .WithPitRooms(6, 7)
            .WithBatRooms(8, 9)
            .WithArrowsRemaining(3)
            .BuildValid();
        var engine = WumpusRulesEngineTestHarness.CreateEngine(explicitState, new ScriptedRandom());

        var hiddenState = WumpusRulesEngineTestHarness.InspectHiddenState(engine);

        AssertEqual(5, hiddenState.PlayerRoom);
        AssertEqual(20, hiddenState.WumpusRoom);
        AssertSequenceEqual([6, 7], hiddenState.PitRooms);
        AssertSequenceEqual([8, 9], hiddenState.BatRooms);
        AssertEqual(3, hiddenState.ArrowsRemaining);

        var impossibleState = HiddenGameStateBuilder.Create()
            .WithPlayerRoom(21)
            .BuildUnchecked();

        AssertThrows<InvalidOperationException>(
            () => WumpusRulesEngineTestHarness.ValidateInvariants(impossibleState));
    }

    public void InvariantChecksCatchDefensiveStateFailures()
    {
        AssertInvariantFailure(
            HiddenGameStateBuilder.Create()
                .WithWumpusRoom(21)
                .BuildUnchecked());
        AssertInvariantFailure(
            HiddenGameStateBuilder.Create()
                .WithPitRooms(6)
                .BuildUnchecked());
        AssertInvariantFailure(
            HiddenGameStateBuilder.Create()
                .WithBatRooms(4)
                .BuildUnchecked());
        AssertInvariantFailure(
            HiddenGameStateBuilder.Create()
                .WithPitRooms(6, 7)
                .WithBatRooms(7, 9)
                .BuildUnchecked());
        AssertInvariantFailure(
            HiddenGameStateBuilder.Create()
                .WithWumpusRoom(1)
                .BuildUnchecked());
        AssertInvariantFailure(
            HiddenGameStateBuilder.Create()
                .WithArrowsRemaining(0)
                .BuildUnchecked());
    }

    public void InvariantChecksRunAfterAcceptedCommands()
    {
        var liveZeroArrowState = HiddenGameStateBuilder.Create()
            .WithArrowsRemaining(0)
            .BuildUnchecked();
        var engine = WumpusRulesEngineTestHarness.CreateEngine(liveZeroArrowState, new ScriptedRandom());

        AssertThrows<InvalidOperationException>(() => engine.MoveTo(2));
    }

    public void CommandsAgainstTerminalGamesThrow()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);

        var terminalView = engine.ShootArrow([2]);

        AssertEqual(PlayerPrompt.TerminalOutcome, terminalView.Prompt);
        AssertThrows<InvalidOperationException>(() => engine.MoveTo(2));
        AssertThrows<InvalidOperationException>(() => engine.ShootArrow([2]));
    }

    public void InvalidCommandsStillReturnStructuredResults()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 20,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);

        var invalidMoveView = engine.MoveTo(20);
        var stateAfterInvalidMove = WumpusRulesEngineTestHarness.InspectHiddenState(engine);
        var invalidShotView = engine.ShootArrow([21]);
        var stateAfterInvalidShot = WumpusRulesEngineTestHarness.InspectHiddenState(engine);

        AssertEqual(PlayerPrompt.StableTurn, invalidMoveView.Prompt);
        AssertEqual(1, invalidMoveView.CurrentRoom);
        AssertEqual(PlayerPrompt.StableTurn, invalidShotView.Prompt);
        AssertEqual(1, invalidShotView.CurrentRoom);
        AssertEqual(1, stateAfterInvalidMove.PlayerRoom);
        AssertEqual(5, stateAfterInvalidMove.ArrowsRemaining);
        AssertEqual(1, stateAfterInvalidShot.PlayerRoom);
        AssertEqual(5, stateAfterInvalidShot.ArrowsRemaining);
    }

    public void StableTurnRendersOriginalCaveViewAfterStartupChoice()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [5, 3],
            BatRooms: [8, 6]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);

        var transcript = ScriptedTextSession.Run($"N{Environment.NewLine}", engine, MessageCatalog.Default);

        AssertEqual($"{StartupInstructionsPrompt}{StableTurnTranscript}", transcript);

        foreach (var hiddenStateLabel in HiddenStateLabels)
        {
            AssertDoesNotContain(hiddenStateLabel, transcript);
        }
    }

    public void StableTurnDeduplicatesAndOrdersAdjacentHazardWarnings()
    {
        var placement = CreatePlacementWithHazardsAdjacentToPlayer();
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);

        var transcript = ScriptedTextSession.Run($"N{Environment.NewLine}", engine, MessageCatalog.Default);
        var stableTurnTranscript = transcript[StartupInstructionsPrompt.Length..];

        AssertEqual(CreateStableTurnTranscript("I SMELL A WUMPUS", "I FEEL A DRAFT"), stableTurnTranscript);
    }

    public void ActionPromptRejectsInvalidCommandsBeforeAcceptingMove()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 20,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);
        var input = string.Join(
            Environment.NewLine,
            ["N", "move", "", "X", "m", "002"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8]) +
            CreateActionPromptTranscript() +
            CreateActionPromptTranscript() +
            CreateActionPromptTranscript() +
            CreateMovePromptTranscript() +
            CreateStableTurnTranscript(room: 2, tunnels: [1, 3, 10]),
            transcript);
    }

    public void MovePromptRejectsInvalidDestinationsBeforeMoving()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 20,
            PitRooms: [6, 7],
            BatRooms: [9, 10]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);
        var input = string.Join(
            Environment.NewLine,
            ["N", "M", "", "2.0", "room 2", "one", "0", "21", "1", "3", "5"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8]) +
            CreateMovePromptTranscript() +
            CreateMovePromptTranscript() +
            CreateMovePromptTranscript() +
            CreateMovePromptTranscript() +
            CreateMovePromptTranscript() +
            CreateMovePromptTranscript() +
            CreateMovePromptTranscript() +
            CreateMovePromptTranscript() +
            CreateMovePromptTranscript() +
            CreateStableTurnTranscript(room: 5, tunnels: [1, 4, 6], "I FEEL A DRAFT"),
            transcript);
    }

    public void MovingIntoPitEndsWithPitLoss()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 20,
            PitRooms: [2, 3],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);
        var input = string.Join(Environment.NewLine, ["N", "M", "2"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "I FEEL A DRAFT") +
            CreateMovePromptTranscript() +
            PitLossCause + Environment.NewLine +
            LossTaunt + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
    }

    public void MovingIntoBatRoomDropsPlayerInStableRoom()
    {
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(
            CreatePlacementWithAdjacentBatRoom(),
            new ScriptedRandom(4));
        var input = string.Join(Environment.NewLine, ["N", "M", "2"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "BATS NEARBY") +
            CreateMovePromptTranscript() +
            BatSnatchEvent + Environment.NewLine +
            CreateStableTurnTranscript(room: 4, tunnels: [3, 5, 14]),
            transcript);
    }

    public void BatTransportIntoPitEndsWithPitLoss()
    {
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(
            CreatePlacementWithAdjacentBatRoom(),
            new ScriptedRandom(6));
        var input = string.Join(Environment.NewLine, ["N", "M", "2"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "BATS NEARBY") +
            CreateMovePromptTranscript() +
            BatSnatchEvent + Environment.NewLine +
            PitLossCause + Environment.NewLine +
            LossTaunt + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
        AssertDoesNotContain("YOU ARE IN ROOM 6", transcript);
    }

    public void BatTransportCanLoopThroughBatRoomsUntilStable()
    {
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(
            CreatePlacementWithAdjacentBatRoom(),
            new ScriptedRandom(2, 9, 4));
        var input = string.Join(Environment.NewLine, ["N", "M", "2"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "BATS NEARBY") +
            CreateMovePromptTranscript() +
            BatSnatchEvent + Environment.NewLine +
            BatSnatchEvent + Environment.NewLine +
            BatSnatchEvent + Environment.NewLine +
            CreateStableTurnTranscript(room: 4, tunnels: [3, 5, 14]),
            transcript);
        AssertDoesNotContain("YOU ARE IN ROOM 2", transcript);
        AssertDoesNotContain("YOU ARE IN ROOM 9", transcript);
    }

    public void MovingIntoWumpusRoomLosesWhenWumpusStaysPut()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement, new ScriptedRandom(0));
        var input = string.Join(Environment.NewLine, ["N", "M", "2"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "I SMELL A WUMPUS") +
            CreateMovePromptTranscript() +
            WumpusEatenCause + Environment.NewLine +
            LossTaunt + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
    }

    public void MovingIntoWumpusRoomSurvivesWhenWumpusMovesAway()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement, new ScriptedRandom(1));
        var input = string.Join(Environment.NewLine, ["N", "M", "2"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "I SMELL A WUMPUS") +
            CreateMovePromptTranscript() +
            CreateStableTurnTranscript(room: 2, tunnels: [1, 3, 10], "I SMELL A WUMPUS"),
            transcript);
    }

    public void BatTransportIntoWumpusRoomLosesWhenWumpusStaysPut()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 4,
            PitRooms: [6, 7],
            BatRooms: [2, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement, new ScriptedRandom(4, 0));
        var input = string.Join(Environment.NewLine, ["N", "M", "2"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "BATS NEARBY") +
            CreateMovePromptTranscript() +
            BatSnatchEvent + Environment.NewLine +
            WumpusEatenCause + Environment.NewLine +
            LossTaunt + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
        AssertDoesNotContain("YOU ARE IN ROOM 4", transcript);
    }

    public void ShootingArrowThroughWumpusRoomWinsImmediately()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 12,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement, new ScriptedRandom());
        var input = string.Join(Environment.NewLine, ["N", "S", "3", "2", "3", "12"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8]) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            WumpusKillCause + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
    }

    public void ShotPromptRejectsInvalidLengthAndRoomInputsBeforeFiring()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 12,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);
        var input = string.Join(
            Environment.NewLine,
            ["N", "S", "", "0", "6", "2.0", "3", "", "21", "room 2", "2", "3", "12"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8]) +
            CreateShootLengthPromptTranscript() +
            CreateShootLengthPromptTranscript() +
            CreateShootLengthPromptTranscript() +
            CreateShootLengthPromptTranscript() +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            WumpusKillCause + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
    }

    public void ArrowCanHitPlayerOnlyAfterLaunch()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 3,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement, new ScriptedRandom(0));
        var input = string.Join(Environment.NewLine, ["N", "S", "2", "1", "3"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8]) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            WumpusKillCause + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
    }

    public void SelfShotShortCircuitsBeforeLaterWumpusHit()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 3,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);
        var input = string.Join(Environment.NewLine, ["N", "S", "3", "2", "1", "3"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8]) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            SelfShotCause + Environment.NewLine +
            LossTaunt + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
    }

    public void InvalidArrowSegmentCanRandomlyBacktrackIntoPlayer()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 20,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement, new ScriptedRandom(0));
        var input = string.Join(Environment.NewLine, ["N", "S", "2", "2", "12"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8]) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            SelfShotCause + Environment.NewLine +
            LossTaunt + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
        AssertDoesNotContain("ARROW PATH", transcript);
        AssertDoesNotContain("ROOM 12", transcript);
    }

    public void LowercaseShootAndRepeatedRoomsAreAccepted()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 4,
            PitRooms: [6, 7],
            BatRooms: [8, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);
        var input = string.Join(Environment.NewLine, ["N", "s", "5", "2", "3", "2", "3", "4"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "BATS NEARBY") +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            WumpusKillCause + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
    }

    public void NonTerminalArrowDeviationRemainsHidden()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 20,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement, new ScriptedRandom(0, 0));
        var input = string.Join(Environment.NewLine, ["N", "S", "1", "12"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8]) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 4),
            transcript);
        AssertDoesNotContain("ARROW PATH", transcript);
        AssertDoesNotContain("ROOM 12", transcript);
    }

    public void MissedShotWakesWumpusAndSpendsOneArrow()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 10,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement, new ScriptedRandom(0, 1));
        var input = string.Join(Environment.NewLine, ["N", "S", "1", "12"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8]) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 4, "I SMELL A WUMPUS"),
            transcript);
        AssertDoesNotContain("ARROW PATH", transcript);
        AssertDoesNotContain("ROOM 12", transcript);
    }

    public void FinalMissAfterWumpusWakeEndsWithArrowExhaustion()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 20,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(
            placement,
            new ScriptedRandom(0, 0, 0, 0, 0, 0, 0, 0, 0, 0));
        var input = CreateRepeatedOneRoomShotInput(shotCount: 5, room: 12);

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8]) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 4) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 3) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 2) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 1) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            ArrowExhaustionCause + Environment.NewLine +
            LossTaunt + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
        AssertDoesNotContain("ARROWS: 0", transcript);
    }

    public void FinalMissWakeCanEndWithWumpusEatenBeforeArrowExhaustion()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement, new ScriptedRandom(0, 0, 0, 0, 1));
        var input = CreateRepeatedOneRoomShotInput(shotCount: 5, room: 5);

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "I SMELL A WUMPUS") +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 4, "I SMELL A WUMPUS") +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 3, "I SMELL A WUMPUS") +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 2, "I SMELL A WUMPUS") +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 1, "I SMELL A WUMPUS") +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            WumpusEatenCause + Environment.NewLine +
            LossTaunt + Environment.NewLine +
            CreateSameSetupPromptTranscript(),
            transcript);
        AssertDoesNotContain(ArrowExhaustionCause, transcript);
        AssertDoesNotContain("ARROWS: 0", transcript);
    }

    public void SameSetupReplayRestoresInitialPlacementAndRunStateAfterTerminalOutcome()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement, new ScriptedRandom(2));
        var input = string.Join(Environment.NewLine, ["N", "S", "1", "5", "S", "2", "2", "3", "Y"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "I SMELL A WUMPUS") +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], arrowsRemaining: 4) +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            WumpusKillCause + Environment.NewLine +
            CreateSameSetupPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "I SMELL A WUMPUS"),
            transcript);
    }

    public void SameSetupReplayRestoresInitialPlacementAfterLoss()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 20,
            PitRooms: [2, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(placement);
        var input = string.Join(Environment.NewLine, ["N", "M", "2", "Y"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], PitWarning) +
            CreateMovePromptTranscript() +
            PitLossCause + Environment.NewLine +
            LossTaunt + Environment.NewLine +
            CreateSameSetupPromptTranscript() +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], PitWarning),
            transcript);
    }

    public void FreshSetupReplayRejectsInvalidAnswersBeforeStartingNewPlacement()
    {
        var placement = new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [6, 7],
            BatRooms: [4, 9]);
        var engine = WumpusRulesEngine.CreateFromInitialPlacement(
            placement,
            new ScriptedRandom(
                1, 100, 100, 100, 0,
                2, 3, 4, 5, 100,
                100, 100, 100, 100, 100,
                100, 100, 100, 100, 100));
        var input = string.Join(Environment.NewLine, ["N", "S", "1", "2", "", "yes", "n"]) + Environment.NewLine;

        var transcript = ScriptedTextSession.Run(input, engine, MessageCatalog.Default);

        AssertEqual(
            StartupInstructionsPrompt +
            CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], "I SMELL A WUMPUS") +
            CreateShootLengthPromptTranscript() +
            CreateShootRoomPromptTranscript() +
            WumpusKillCause + Environment.NewLine +
            CreateSameSetupPromptTranscript() +
            CreateSameSetupPromptTranscript() +
            CreateSameSetupPromptTranscript() +
            CreateStableTurnTranscript(room: 5, tunnels: [1, 4, 6], "I SMELL A WUMPUS", "I FEEL A DRAFT"),
            transcript);
    }

    public void MessageCatalogPreservesCanonicalSpecPhrases()
    {
        var catalog = MessageCatalog.Default;

        AssertEqual(StartupInstructionsPrompt, catalog.Render(PlayerView.StartupInstructionsChoice()));
        AssertEqual(CreateActionPromptTranscript(), catalog.Render(PlayerView.ActionChoice()));
        AssertEqual(CreateMovePromptTranscript(), catalog.Render(PlayerView.MoveDestinationChoice()));
        AssertEqual(CreateShootLengthPromptTranscript(), catalog.Render(PlayerView.ShootLengthChoice()));
        AssertEqual(CreateShootRoomPromptTranscript(), catalog.Render(PlayerView.ShootRoomChoice()));
        AssertEqual(CreateSameSetupPromptTranscript(), catalog.Render(PlayerView.SameSetupChoice()));
        AssertEqual(
            CreateStableTurnTranscript(WumpusWarning, BatsWarning, PitWarning),
            catalog.Render(PlayerView.StableTurn(
                [HazardWarning.Wumpus, HazardWarning.Bats, HazardWarning.Pit],
                currentRoom: 1,
                tunnels: [2, 5, 8],
                arrowsRemaining: 5)));
        AssertEqual(
            BatSnatchEvent + Environment.NewLine +
            PitLossCause + Environment.NewLine +
            LossTaunt + Environment.NewLine,
            catalog.Render(PlayerView.TerminalOutcome(TerminalOutcomeReason.FallenInPit, [TurnEvent.BatSnatch])));
        AssertEqual(
            WumpusEatenCause + Environment.NewLine +
            LossTaunt + Environment.NewLine,
            catalog.Render(PlayerView.TerminalOutcome(TerminalOutcomeReason.WumpusEaten)));
        AssertEqual(
            WumpusKillCause + Environment.NewLine,
            catalog.Render(PlayerView.TerminalOutcome(TerminalOutcomeReason.KilledWumpus)));
    }

    public void ModernFallbackMessagesAreLimitedToUnspecifiedHistoricalPhrases()
    {
        var catalog = MessageCatalog.Default;

        AssertEqual(
            SelfShotCause + Environment.NewLine +
            LossTaunt + Environment.NewLine,
            catalog.Render(PlayerView.TerminalOutcome(TerminalOutcomeReason.SelfShot)));
        AssertEqual(
            ArrowExhaustionCause + Environment.NewLine +
            LossTaunt + Environment.NewLine,
            catalog.Render(PlayerView.TerminalOutcome(TerminalOutcomeReason.ArrowExhaustion)));
    }

    public void PlayerViewDoesNotExposeHiddenStateOrSpatialHints()
    {
        var publicPropertyNames = typeof(PlayerView)
            .GetProperties()
            .Select(property => property.Name)
            .ToArray();

        foreach (var hiddenProperty in HiddenOrSpatialPlayerViewProperties)
        {
            AssertFalse(
                publicPropertyNames.Contains(hiddenProperty),
                $"PlayerView must not expose hidden or non-canonical spatial property '{hiddenProperty}'.");
        }
    }

    private static InitialPlacement CreatePlacementWithHazardsAdjacentToPlayer()
    {
        return new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 2,
            PitRooms: [5, 8],
            BatRooms: [3, 4]);
    }

    private static InitialPlacement CreatePlacementWithAdjacentBatRoom()
    {
        return new InitialPlacement(
            PlayerRoom: 1,
            WumpusRoom: 20,
            PitRooms: [6, 7],
            BatRooms: [2, 9]);
    }

    private static string CreateStableTurnTranscript(params string[] warnings)
    {
        return CreateStableTurnTranscript(room: 1, tunnels: [2, 5, 8], warnings);
    }

    private static string CreateStableTurnTranscript(int room, IReadOnlyList<int> tunnels, params string[] warnings)
    {
        return CreateStableTurnTranscript(room, tunnels, arrowsRemaining: 5, warnings);
    }

    private static string CreateStableTurnTranscript(
        int room,
        IReadOnlyList<int> tunnels,
        int arrowsRemaining,
        params string[] warnings)
    {
        var stableTurnLines = warnings.Concat(
            [
                $"YOU ARE IN ROOM {room}",
                $"TUNNELS LEAD TO {string.Join(' ', tunnels)}",
                $"ARROWS: {arrowsRemaining}",
                "SHOOT OR MOVE (S-M)?",
                string.Empty
            ]);

        return string.Join(Environment.NewLine, stableTurnLines);
    }

    private static string CreateActionPromptTranscript()
    {
        return "SHOOT OR MOVE (S-M)?" + Environment.NewLine;
    }

    private static string CreateMovePromptTranscript()
    {
        return "WHERE TO?" + Environment.NewLine;
    }

    private static string CreateShootLengthPromptTranscript()
    {
        return "NO. OF ROOMS(1-5)?" + Environment.NewLine;
    }

    private static string CreateShootRoomPromptTranscript()
    {
        return "ROOM #?" + Environment.NewLine;
    }

    private static string CreateSameSetupPromptTranscript()
    {
        return SameSetupPrompt + Environment.NewLine;
    }

    private static string CreateRepeatedOneRoomShotInput(int shotCount, int room)
    {
        var inputLines = new List<string> { "N" };

        for (var shotNumber = 0; shotNumber < shotCount; shotNumber++)
        {
            inputLines.Add("S");
            inputLines.Add("1");
            inputLines.Add(room.ToString());
        }

        return string.Join(Environment.NewLine, inputLines) + Environment.NewLine;
    }

    private static void AssertEqual<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException(
                $"Expected '{expected}', but got '{actual}'.");
        }
    }

    private static void AssertTrue(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void AssertFalse(bool condition, string message)
    {
        AssertTrue(!condition, message);
    }

    private static void AssertSequenceEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual)
    {
        var expectedValues = expected.ToArray();
        var actualValues = actual.ToArray();

        if (!expectedValues.SequenceEqual(actualValues))
        {
            throw new InvalidOperationException(
                $"Expected '{string.Join(", ", expectedValues)}', but got '{string.Join(", ", actualValues)}'.");
        }
    }

    private static void AssertThrows<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"Expected {typeof(TException).Name} to be thrown.");
    }

    private static void AssertInvariantFailure(HiddenGameState state)
    {
        AssertThrows<InvalidOperationException>(
            () => WumpusRulesEngineTestHarness.ValidateInvariants(state));
    }

    private static void AssertDoesNotContain(string unexpected, string actual)
    {
        if (actual.Contains(unexpected, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Expected transcript not to contain '{unexpected}', but got:{Environment.NewLine}{actual}");
        }
    }
}

internal static class ScriptedTextSession
{
    public static string Run(string input)
    {
        return Run(input, WumpusRulesEngine.CreateNew(), MessageCatalog.Default);
    }

    public static string Run(
        string input,
        IWumpusRulesEngine engine,
        IMessageCatalog messageCatalog)
    {
        using var reader = new StringReader(input);
        using var writer = new StringWriter();

        WumpusConsoleHost.Run(reader, writer, engine, messageCatalog);

        return writer.ToString();
    }
}

internal sealed class RecordingRulesEngine(PlayerView playerViewToReturn) : IWumpusRulesEngine
{
    public bool WasStarted { get; private set; }
    public bool WasInstructionChoiceApplied { get; private set; }

    public PlayerView Start()
    {
        WasStarted = true;
        return playerViewToReturn;
    }

    public PlayerView ChooseStartupInstructions(bool showInstructions)
    {
        WasInstructionChoiceApplied = true;
        return playerViewToReturn;
    }

    public PlayerView ChooseSameSetupReplay(bool useSameSetup)
    {
        return playerViewToReturn;
    }

    public PlayerView MoveTo(int destinationRoom)
    {
        return playerViewToReturn;
    }

    public PlayerView ShootArrow(IReadOnlyList<int> path)
    {
        return playerViewToReturn;
    }
}

internal sealed class RecordingMessageCatalog(string renderedPromptToReturn) : IMessageCatalog
{
    public PlayerView? LastRenderedView { get; private set; }

    public string Render(PlayerView playerView)
    {
        LastRenderedView = playerView;
        return renderedPromptToReturn;
    }
}

internal sealed class ScriptedRandom(params int[] values) : Random
{
    private readonly Queue<int> _values = new(values);

    public override int Next()
    {
        var value = DequeueValue();

        if (value < 0)
        {
            throw new InvalidOperationException(
                $"Scripted random value {value} is outside expected range [0, {int.MaxValue}).");
        }

        return value;
    }

    public override int Next(int minValue, int maxValue)
    {
        var value = DequeueValue();

        if (value < minValue || value >= maxValue)
        {
            throw new InvalidOperationException(
                $"Scripted random value {value} is outside expected range [{minValue}, {maxValue}).");
        }

        return value;
    }

    private int DequeueValue()
    {
        if (_values.Count == 0)
        {
            throw new InvalidOperationException("No scripted random values remain.");
        }

        return _values.Dequeue();
    }
}
