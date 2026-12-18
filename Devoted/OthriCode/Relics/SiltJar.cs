using BaseLib.Abstracts;
using BaseLib.Extensions;
using Devoted.OthriCode.Cards;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Devoted.OthriCode.Relics;

public sealed class SiltJar : OthriRelic
{
    public SiltJar()
    {
        this.AddCustomAncientSpawnCondition(ancient => ancient.Owner == null ||
            ancient.Owner.Deck.Cards.Any(card => card.IsTransformable && card.Type != CardType.Quest));
    }

    public override List<(string, string)> Localization => new RelicLoc("Silt Jar",
        "Choose up to {Cards:diff()} cards to [gold]Transform[/gold] into [gold]Runoff[/gold].",
        string.Empty);

    public override bool HasUponPickupEffect => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(4)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromCardWithCardHoverTips<Runoff>();

    public override async Task AfterObtained()
    {
        var prefs = new CardSelectorPrefs(new MegaCrit.Sts2.Core.Localization.LocString("card_selection", "DEVOTED-TO_RUNOFF"), 0, DynamicVars.Cards.IntValue)
        {
            RequireManualConfirmation = true
        };
        var selected = await CardSelectCmd.FromDeckForTransformation(Owner, prefs,
            card => new CardTransformation(card, MakeRunoff(card, forPreview: true)));
        var transformations = selected.Select(card => new CardTransformation(card, MakeRunoff(card, forPreview: false))).ToList();
        if (transformations.Count > 0)
            await CardCmd.Transform(transformations, Owner.PlayerRng.Transformations);
    }

    private CardModel MakeRunoff(CardModel original, bool forPreview)
    {
        var card = forPreview ? ModelDb.Card<Runoff>().ToMutable() : Owner.RunState.CreateCard<Runoff>(Owner);
        if (original.IsUpgraded && card.IsUpgradable)
        {
            if (forPreview)
                card.UpgradeInternal();
            else
                CardCmd.Upgrade(card);
        }

        if (original.Enchantment?.MutableClone() is EnchantmentModel enchantment && enchantment.CanEnchant(card))
        {
            if (forPreview)
            {
                card.EnchantInternal(enchantment, enchantment.Amount);
                enchantment.ModifyCard();
            }
            else
            {
                CardCmd.Enchant(enchantment, card, enchantment.Amount);
            }
        }
        return card;
    }
}
