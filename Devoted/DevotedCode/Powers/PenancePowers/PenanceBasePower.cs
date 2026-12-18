using Devoted.DevotedCode.Cards.Uncommon;
using Devoted.DevotedCode.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Powers.PenancePowers;

public abstract class PenanceBasePower : DevotedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    protected virtual bool RequiresEnemy => false;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Player == null || cardPlay.Card.Owner != Owner.Player)
            return;
        bool tagged = cardPlay.Card.Tags.Contains(MyCustomEnums.PenanceTrigger);
        bool crusade = cardPlay.Card.Tags.Contains(CardTag.Strike) && Owner.GetPowerAmount<CrusadePower>() > 0;
        if (!tagged && !crusade)
            return;

        await ResolveTriggers(choiceContext, null, cardPlay.Card, randomTarget: true);
    }

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext,
        Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || !props.IsPoweredAttack() || result.UnblockedDamage <= 0)
            return;
        if (RequiresEnemy && dealer == null)
            return;
        await ResolveTriggers(choiceContext, dealer, cardSource);
    }

    // Used for non-card-play triggers, not for cards which already have PenanceTrigger.
    internal static async Task Trigger(PlayerChoiceContext context, Creature owner, Creature? target, CardModel? source)
    {
        if (owner.Player == null || owner.CombatState == null || !owner.IsAlive)
            return;
        foreach (var power in owner.Powers.OfType<PenanceBasePower>().ToArray())
        {
            if (power.Amount <= 0 || !owner.Powers.Contains(power))
                continue;
            await power.ResolveTriggers(context, target, source, randomTarget: target == null);
        }
    }

    private static Creature? FindRandomEnemy(Creature owner)
    {
        var enemies = owner.CombatState?.HittableEnemies;
        if (owner.Player == null || enemies == null || enemies.Count == 0)
            return null;
        return owner.Player.RunState.Rng.CombatTargets.NextItem<Creature>(enemies);
    }

    private async Task ResolveTriggers(PlayerChoiceContext context, Creature? target,
        CardModel? source, bool randomTarget = false)
    {
        if (Owner.Player == null || Amount <= 0 || !Owner.Powers.Contains(this))
            return;
        int triggers = Owner.GetPowerAmount<ReckoningPower>() + 1;
        for (int i = 0; i < triggers; i++)
        {
            if (Amount <= 0 || !Owner.Powers.Contains(this))
                break;
            if (RequiresEnemy && (target == null || Owner.CombatState?.HittableEnemies.Contains(target) != true))
            {
                if (!randomTarget) break;
                target = FindRandomEnemy(Owner);
                if (target == null) break;
            }
            var recipient = Owner;
            Flash();
            await ResolveReward(context, target, source);

            // Atonement: heal per individual resolution, including Reckoning repeats.
            int heal = Owner.GetPowerAmount<AtonementPower>();
            if (heal > 0)
                await CreatureCmd.Heal(Owner, heal);

            // Consume one Penance stack 
            bool last = Amount <= 1;
            if (last)
                await PowerCmd.Remove(this);
            else
                await PowerCmd.ModifyAmount(context, this, -1, Owner, source);

            // Notify only on actual reward resolution, including the final consumed stack.
            await NotifyResolved(context, recipient);
            if (last)
                break;
        }
    }

    // Notify from the resolution itself, including the final charge removed outright.
    private static async Task NotifyResolved(PlayerChoiceContext context, Creature owner)
    {
        var state = owner.Player?.PlayerCombatState;
        if (state == null || owner.CombatState == null)
            return;
        MarchOfSorrows.RecordResolution(state, owner.CombatState);
        if (owner.GetPower<AbsolutionPower>() is { Amount: > 0 } absolution)
            await absolution.WaxForActivation(context);
        if (owner.GetPower<AbsolutionPlusPower>() is { Amount: > 0 } absolutionPlus)
            await absolutionPlus.WaxForActivation(context);
        foreach (var martyr in owner.Powers.OfType<MartyrsTestamentPower>().ToArray())
            if (owner.Powers.Contains(martyr))
                martyr.OnPenanceResolved();
    }

    protected abstract Task ResolveReward(PlayerChoiceContext context, Creature? target, CardModel? source);
}
