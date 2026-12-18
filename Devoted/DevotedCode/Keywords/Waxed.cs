using MegaCrit.Sts2.Core.Entities.Players;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Devoted.DevotedCode.Keywords;


[HarmonyPatch(typeof(CardModel))]
public class Waxed
{
    public static readonly SpireField<CardModel, bool> IsWax = new(
        () => false);
    

    
    public static LocString SelectionPrompt => new("card_selection", "DEVOTED-TO_WAX");

    public static bool IsValidWaxTarget(CardModel card) =>
        !card.Keywords.Contains(MyCustomEnums.Waxed) &&
        !card.Keywords.Contains(CardKeyword.Exhaust);

    internal static IEnumerable<CardModel> OutsideExhaust(Player owner) =>
        owner.PlayerCombatState?.AllCards.Where(c => c.Keywords.Contains(MyCustomEnums.Waxed)
            && c.Pile is { Type: not PileType.Exhaust }) ?? Enumerable.Empty<CardModel>();

    internal static async Task<int> ExhaustAll(PlayerChoiceContext context, Player owner)
    {
        var targets = OutsideExhaust(owner).ToArray();
        int exhausted = 0;
        foreach (var card in targets)
        {
            if (card.Pile is not { Type: not PileType.Exhaust }) continue;
            if (await CardCmd.Exhaust(context, card) is { success: true })
                exhausted++;
        }
        return exhausted;
    }

    public static void Apply(CardModel card)
    {
        if (!IsValidWaxTarget(card))
            return;
        IsWax.Set(card, false);
        CardCmd.ApplyKeyword(card, MyCustomEnums.Waxed);
    }

    public static LocString WaxKeywordPrefix =>
        new("card_keywords", "DEVOTED-WAXED.wasCardPrefix");
    
    public static LocString MeltedWaxKeywordPrefix =>
        new("card_keywords", "DEVOTED-WAXED.wasCardPrefixMelting");
    
    [HarmonyPatch(nameof(CardModel.Title), MethodType.Getter)]
    [HarmonyPrefix]
    private static bool PrefixTitle(CardModel __instance, ref string __result)
    {
        if (!__instance.Keywords.Contains(MyCustomEnums.Waxed))
            return true;

        var prefix = WaxKeywordPrefix;
        if (IsWax.Get(__instance))
        {
            prefix = MeltedWaxKeywordPrefix;
        }
        
        string baseTitle = prefix.GetFormattedText() 
                           + __instance.TitleLocString.GetFormattedText();

        __result = baseTitle + GetUpgradeSuffix(__instance);
        return false;
    }

    private static string GetUpgradeSuffix(CardModel card)
    {
        if (!card.IsUpgraded)
            return "";

        if (card.MaxUpgradeLevel <= 1)
            return "+";

        return $"+{card.CurrentUpgradeLevel}";
    }
    
    [HarmonyPatch(nameof(CardModel.OnPlayWrapper))]
    [HarmonyPrefix]
    private static void PrepareResultPile(CardModel __instance)
    {
        // A second ordinary play can go through the normal result-pile command.
        if (__instance.Keywords.Contains(MyCustomEnums.Waxed) && IsWax.Get(__instance)
            && __instance.Type != CardType.Power && !__instance.IsDupe)
            __instance.ExhaustOnNextPlay = true;
    }
}

// The game chooses a result pile BEFORE it computes the actual series length.
// Wait for the last real play, including Echo Form and Duplication,
//  instead of predicting the count or running play-count hooks twice.
[HarmonyPatch(typeof(MegaCrit.Sts2.Core.Hooks.Hook), nameof(MegaCrit.Sts2.Core.Hooks.Hook.AfterCardPlayed))]
internal static class WaxSeriesCompletion
{
    [HarmonyPostfix]
    private static void FinishSeries(PlayerChoiceContext choiceContext, CardPlay cardPlay, ref Task __result)
    {
        if (cardPlay.Card.Keywords.Contains(MyCustomEnums.Waxed))
            __result = FinishAfterListeners(__result, choiceContext, cardPlay);
    }

    private static async Task FinishAfterListeners(Task listeners, PlayerChoiceContext context, CardPlay play)
    {
        await listeners;
        var card = play.Card;
        bool melted = Waxed.IsWax.Get(card);
        Waxed.IsWax.Set(card, true);
        if (!melted || !play.IsLastInSeries || play.ResultPile == PileType.Exhaust ||
            card.Pile?.Type != PileType.Play || !play.Player.Creature.IsAlive) return;

        // Moving it out of Play makes the wrapper skip its previously chosen destination.
        await CardCmd.Exhaust(context, card);
    }
}
