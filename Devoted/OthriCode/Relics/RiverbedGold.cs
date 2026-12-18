using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;

namespace Devoted.OthriCode.Relics;

public sealed class RiverbedGold : OthriRelic
{
    public override List<(string, string)> Localization => new RelicLoc("Riverbed Gold",
        "Whenever you enter a Treasure Room, gain {Gold:diff()} [gold]Gold[/gold]. If you have an empty [gold]Potion[/gold] slot, obtain a random [gold]Rare Potion[/gold].",
        string.Empty);

    protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(75)];

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is not TreasureRoom)
            return;

        Flash();
        await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, Owner);
        if (!Owner.HasOpenPotionSlots)
            return;

        var rarePotions = PotionFactory.GetPotionOptions(Owner)
            .Where(potion => potion.Rarity == PotionRarity.Rare)
            .Distinct()
            .OrderBy(potion => potion.Id.Entry, StringComparer.Ordinal)
            .ToArray();
        if (rarePotions.Length == 0)
            return;

        var potion = Owner.PlayerRng.NonCombatGeneration.NextItem(rarePotions);
        if (potion != null)
            await PotionCmd.TryToProcure(potion.ToMutable(), Owner);
    }
}
