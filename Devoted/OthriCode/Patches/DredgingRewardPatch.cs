using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using Devoted.DevotedCode;
using Devoted.OthriCode.Relics;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;

namespace Devoted.OthriCode.Patches;


[HarmonyPatch]
internal static class DredgingRewardPatch
{
    private sealed class RewardProgress
    {
        public bool TookCard { get; set; }
        public bool RecordedSkip { get; set; }
    }

    private static readonly ConditionalWeakTable<CardReward, RewardProgress> Progress = new();
    internal static bool CanTrackPicks { get; private set; }

    [HarmonyPatch(typeof(CardReward), nameof(CardReward.OnSkipped))]
    [HarmonyPostfix]
    private static void CaptureSkippedReward(CardReward __instance)
    {
        if (!CanTrackPicks || __instance.Player.GetRelic<DredgingHook>() is not { IsMelted: false } hook)
            return;

        var progress = Progress.GetValue(__instance, static _ => new RewardProgress());
        if (progress.TookCard || progress.RecordedSkip)
            return;

        progress.RecordedSkip = true;
        hook.RecordSkippedReward(__instance.Cards);
    }

    private static void MarkCardTaken(CardReward reward) =>
        Progress.GetValue(reward, static _ => new RewardProgress()).TookCard = true;

    [HarmonyPatch]
    private static class TrackSuccessfulCardPick
    {
        private static readonly MethodBase? PickMethod = FindPickMethod();

        [HarmonyPrepare]
        private static bool Prepare()
        {
            if (PickMethod != null)
                return true;

            ReportUnsupportedGameBuild();
            return false;
        }

        private static MethodBase TargetMethod() => PickMethod!;

        private static MethodBase? FindPickMethod()
        {
            var onSelect = AccessTools.DeclaredMethod(typeof(CardReward), "OnSelect");
            return onSelect?.GetCustomAttribute<AsyncStateMachineAttribute>() == null
                ? null
                : AccessTools.AsyncMoveNext(onSelect);
        }

        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
        {
            var code = instructions.ToList();
            var rewardField = AccessTools.DeclaredField(original.DeclaringType, "<>4__this");
            var listAdd = AccessTools.DeclaredMethod(typeof(List<CardModel>), nameof(List<CardModel>.Add));
            var pickSites = code.Select((instruction, index) => (instruction, index))
                .Where(entry => entry.instruction.Calls(listAdd)).Select(entry => entry.index).ToArray();
            if (rewardField?.FieldType != typeof(CardReward) || pickSites.Length != 1)
            {
                ReportUnsupportedGameBuild();
                return code;
            }

            
            code.InsertRange(pickSites[0] + 1,
            [
                new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Ldfld, rewardField),
                new CodeInstruction(OpCodes.Call, AccessTools.DeclaredMethod(typeof(DredgingRewardPatch), nameof(MarkCardTaken)))
            ]);
            CanTrackPicks = true;
            return code;
        }

        private static void ReportUnsupportedGameBuild() =>
            MainFile.Logger.Error("Dredging Hook could not locate the successful card-pick path. Its offer is disabled on this game build.");
    }
}
