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
    

    
    // Common eligibility rules; selection-specific Unplayable restrictions remain opt-in.
    public static bool IsValidWaxTarget(CardModel card) =>
        !card.Keywords.Contains(MyCustomEnums.Waxed) &&
        !card.Keywords.Contains(CardKeyword.Exhaust);

    public static bool IsPlayableWaxTarget(CardModel card) =>
        IsValidWaxTarget(card) && !card.Keywords.Contains(CardKeyword.Unplayable);

    public static void Apply(CardModel card)
    {
        if (card.Keywords.Contains(MyCustomEnums.Waxed))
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
    private static void OnPlayHOok(CardModel __instance, PlayerChoiceContext choiceContext,
        Creature? target,
        bool isAutoPlay,
        ResourceInfo resources,
        bool skipCardPileVisuals = false)
    {
        if (__instance.Keywords.Contains(MyCustomEnums.Waxed))
        {
            if (IsWax.Get(__instance) || __instance.GetEnchantedReplayCount() > 0)
                __instance.ExhaustOnNextPlay = true;
            IsWax.Set(__instance, true);
        }
    }
}
