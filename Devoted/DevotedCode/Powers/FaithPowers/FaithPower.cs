using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using Devoted.DevotedCode.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Devoted.DevotedCode.Powers.FaithPowers;


public class FaithPower : DevotedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override bool AllowNegative => true;

    // Faith can be removed at zero. Keep the secondary cycle variable on the native
    // combat state rather than the transient Power instance, without changing its lifetime.
    private static readonly SpireField<PlayerCombatState, int> CompletedCycles = new(() => 0);

    internal static int GetCompletedCycles(Creature owner) =>
        owner.Player?.PlayerCombatState is { } state ? CompletedCycles.Get(state) : 0;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()]; 
    
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext ctx,
        PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        var player = Owner.Player;
        MainFile.Logger.Info($"Faith amount gained: {amount}");
        if (power is not FaithPower || amount <= 0 || applier != Owner || player == null)
            return;

        MainFile.Logger.Info($"Total player amount: {Amount}");

        var trigger = Math.Floor((decimal)(Amount / 10));
        if (trigger < 1)
            return;

        var zeal = player.Creature.GetPowerAmount<ZealPower>();
        var devotion = (decimal)player.Creature.GetPowerAmount<DevotionPower>();

        var vigorGainPerTrigger = Math.Max(0, 5 + zeal);
        var totalVigor = vigorGainPerTrigger * trigger;

        await PowerCmd.Apply<VigorPower>(ctx, Owner, totalVigor, applier, cardSource, true);
        if (player.PlayerCombatState is { } state)
            CompletedCycles.Set(state, CompletedCycles.Get(state) + (int)trigger);

        // Beacon is a passive Power, like Atonement. Share only Faith-generated Vigor.
        if (totalVigor > 0 && Owner.GetPowerAmount<BeaconOfFaithPower>() > 0 && Owner.CombatState is { } combat)
        {
            foreach (var ally in combat.PlayerCreatures.Where(c => c.IsAlive && c.IsPlayer && c != Owner).ToArray())
                await PowerCmd.Apply<VigorPower>(ctx, ally, totalVigor, Owner, cardSource, true);
        }

        
        var remainder = Amount - (10 * trigger);
        var finalFaith = remainder + devotion;

        var delta = finalFaith - Amount;

        await PowerCmd.ModifyAmount(ctx, this, delta, Owner, cardSource);
    }
}
