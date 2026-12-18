using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.OthriCode.Relics;

public sealed class Bankstone : OthriRelic
{
    private bool _spent;

    public override List<(string, string)> Localization => new RelicLoc("Bankstone",
        "Start each combat with {Block:diff()} [gold]Block[/gold]. The first time an enemy breaks your [gold]Block[/gold] each combat, gain {Block:diff()} [gold]Block[/gold].",
        string.Empty);

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8, ValueProp.Unpowered)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    public override async Task BeforeCombatStart()
    {
        _spent = false;
        Status = RelicStatus.Normal;
        if (!Owner.Creature.IsAlive)
            return;

        Flash();
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, null);
    }

    public override async Task AfterBlockBroken(PlayerChoiceContext choiceContext, Creature target, Creature? breaker)
    {
        if (_spent || target != Owner.Creature || !target.IsAlive || breaker == null || breaker.Side == target.Side)
            return;

        _spent = true;
        Flash();
        Status = RelicStatus.Disabled;
        await CreatureCmd.GainBlock(target, DynamicVars.Block, null);
    }
}
