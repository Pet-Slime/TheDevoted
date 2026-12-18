using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Devoted.OthriCode.Relics;

public sealed class Undertow : OthriRelic
{
    public override List<(string, string)> Localization => new RelicLoc("Undertow",
        "Gain {Energy:energyIcons()} at the start of each turn.\nAt the end of your turn, [gold]Exhaust[/gold] the leftmost card still in your [gold]Hand[/gold].",
        string.Empty);

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.ForEnergy(this), HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    public override decimal ModifyMaxEnergy(Player player, decimal amount) =>
        player == Owner ? amount + DynamicVars.Energy.BaseValue : amount;

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || !player.Creature.IsAlive)
            return;

        var card = PileType.Hand.GetPile(player).Cards.FirstOrDefault();
        if (card == null)
            return;

        Flash();
        await CardCmd.Exhaust(choiceContext, card);
    }
}
