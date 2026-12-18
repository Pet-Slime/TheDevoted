using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace Devoted.OthriCode.Relics;

public sealed class RiverChart : OthriRelic
{
    public RiverChart()
    {
        this.AddCustomAncientSpawnCondition(ancient => ancient.Owner?.RunState.GameMode != GameMode.Blitz);
    }

    [SavedProperty]
    public int LastVisitAct { get; private set; }

    [SavedProperty]
    public int LastVisitColumn { get; private set; }

    [SavedProperty]
    public int LastVisitRow { get; private set; }

    [SavedProperty]
    public int PendingCrossroads { get; private set; }

    public override bool ShowCounter => IsMutable && PendingCrossroads > 0;
    public override int DisplayAmount => PendingCrossroads;

    public override List<(string, string)> Localization => new RelicLoc("River Chart",
        "Whenever you leave a room with [blue]2[/blue] or more paths forward, gain [blue]1[/blue] [gold]Strength[/gold] and [blue]1[/blue] [gold]Dexterity[/gold] at the start of your next combat.",
        string.Empty);

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<DexterityPower>()];

    public override Task AfterObtained()
    {
        var run = Owner.RunState;
        if (run.CurrentMapCoord is { } current)
            RecordVisit(run.CurrentActIndex, current);
        return Task.CompletedTask;
    }

    public override Task BeforeRoomEntered(AbstractRoom room)
    {
        var run = Owner.RunState;
        var visited = run.VisitedMapCoords;
        if (run.CurrentRoomCount != 1 || run.CurrentMapCoord is not { } destination)
            return Task.CompletedTask;

        if (LastVisitAct == run.CurrentActIndex + 1 && visited.Count >= 2)
        {
            var departure = visited[^2];
            if (departure.col == LastVisitColumn && departure.row == LastVisitRow &&
                run.Map.GetPoint(departure) is { Children.Count: >= 2 } crossroads &&
                crossroads.Children.Any(child => child.coord.Equals(destination)))
            {
                PendingCrossroads++;
                InvokeDisplayAmountChanged();
            }
        }

        RecordVisit(run.CurrentActIndex, destination);
        return Task.CompletedTask;
    }

    public override async Task BeforeCombatStart()
    {
        if (PendingCrossroads <= 0 || !Owner.Creature.IsAlive)
            return;

        int amount = PendingCrossroads;
        PendingCrossroads = 0;
        Flash();
        InvokeDisplayAmountChanged();
        var choiceContext = new BlockingPlayerChoiceContext();
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, amount, Owner.Creature, null);
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, amount, Owner.Creature, null);
    }

    private void RecordVisit(int actIndex, MapCoord coordinate)
    {
        LastVisitAct = actIndex + 1;
        LastVisitColumn = coordinate.col;
        LastVisitRow = coordinate.row;
    }
}
