using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Devoted.OthriCode.Relics;

public sealed class RiverStone : OthriRelic
{
    public override List<(string, string)> Localization => new RelicLoc("River Stone",
        "Whenever you shuffle your [gold]Draw Pile[/gold], the most expensive card in your [gold]Hand[/gold] costs {Energy:energyIcons()} less this combat.",
        string.Empty);

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    public override Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)
    {
        if (shuffler != Owner)
            return Task.CompletedTask;

        var card = PileType.Hand.GetPile(shuffler).Cards
            .Where(card => !card.EnergyCost.CostsX && !card.Keywords.Contains(CardKeyword.Unplayable))
            .Select(card => (Card: card, Cost: card.EnergyCost.GetWithModifiers(CostModifiers.All)))
            .Where(entry => entry.Cost > 0)
            .OrderByDescending(entry => entry.Cost)
            .Select(entry => entry.Card)
            .FirstOrDefault();
        if (card == null)
            return Task.CompletedTask;

        Flash();
        card.EnergyCost.AddThisCombat(-DynamicVars.Energy.IntValue);
        card.InvokeEnergyCostChanged();
        return Task.CompletedTask;
    }
}
