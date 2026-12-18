using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace Devoted.OthriCode.Relics;

[Pool(typeof(EventRelicPool))]
public abstract class OthriRelic : CustomRelicModel
{
    private string ArtName => Id.Entry.RemovePrefix().ToLowerInvariant();

    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => $"res://Othri/images/relics/{ArtName}.png";
    protected override string PackedIconOutlinePath => $"res://Othri/images/relics/{ArtName}_outline.png";
    protected override string BigIconPath => $"res://Othri/images/relics/big/{ArtName}.png";
}
