using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Devoted.OthriCode.Relics;

public sealed class LowWaterMark : OthriRelic
{
    public override List<(string, string)> Localization => new RelicLoc("Low Water Mark",
        "Whenever you would draw one or more cards, draw {Cards:diff()} additional card if your [gold]Draw Pile[/gold] has [blue]{PileLimit}[/blue] or fewer cards.",
        string.Empty);

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(1), new DynamicVar("PileLimit", 20)];

    internal decimal AdjustDraw(Player player, decimal count)
    {
        if (player != Owner || IsMelted || count <= 0 || player.PlayerCombatState is not { } state ||
            state.DrawPile.Cards.Count > DynamicVars["PileLimit"].IntValue)
            return count;

        return count + DynamicVars.Cards.BaseValue;
    }
}
