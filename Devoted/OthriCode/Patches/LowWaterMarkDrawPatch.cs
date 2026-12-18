using Devoted.OthriCode.Relics;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Devoted.OthriCode.Patches;

[HarmonyPatch(typeof(CardPileCmd), nameof(CardPileCmd.Draw),
    new Type[] { typeof(PlayerChoiceContext), typeof(decimal), typeof(Player), typeof(bool) })]
internal static class LowWaterMarkDrawPatch
{
    [HarmonyPrefix]
    private static void AdjustRequest(Player player, ref decimal count)
    {
        if (count > 0 && player.GetRelic<LowWaterMark>() is { } relic)
            count = relic.AdjustDraw(player, count);
    }
}
