using BaseLib.Abstracts;
using Devoted.OthriCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;

namespace Devoted.OthriCode.Relics;

public sealed class BentReed : OthriRelic
{
    public override List<(string, string)> Localization => new RelicLoc("Bent Reed",
        "Upon pickup, add [gold]Change Course[/gold] to your [gold]Deck[/gold].",
        string.Empty);

    public override bool HasUponPickupEffect => true;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromCardWithCardHoverTips<ChangeCourse>();

    public override async Task AfterObtained()
    {
        var card = Owner.RunState.CreateCard<ChangeCourse>(Owner);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(card, PileType.Deck));
    }
}
