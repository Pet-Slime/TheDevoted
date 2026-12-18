using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Devoted.OthriCode.Relics;

public sealed class HeadwaterFlask : OthriRelic
{
    public override List<(string, string)> Localization => new RelicLoc("Headwater Flask",
        "Start each combat with an additional {Energy:energyIcons()}.\nWhenever you shuffle your [gold]Draw Pile[/gold], gain {ShuffleEnergy:energyIcons()} next turn.",
        string.Empty);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(2), new EnergyVar("ShuffleEnergy", 1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.ForEnergy(this)];

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner || player.PlayerCombatState?.TurnNumber != 1)
            return;

        Flash();
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, player);
    }

    public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)
    {
        if (shuffler != Owner)
            return;

        Flash();
        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature,
            DynamicVars["ShuffleEnergy"].BaseValue, Owner.Creature, null);
    }
}
