using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Devoted.OthriCode.Cards;

[Pool(typeof(EventCardPool))]
public abstract class OthriCard(int cost, CardType type, TargetType target)
    : CustomCardModel(cost, type, CardRarity.Ancient, target)
{
    private string ArtName => Id.Entry.RemovePrefix().ToLowerInvariant();

    public override string CustomPortraitPath => $"res://Othri/images/cards/big/{ArtName}.png";
    public override string PortraitPath => $"res://Othri/images/cards/{ArtName}.png";
    public override string BetaPortraitPath => PortraitPath;
}
