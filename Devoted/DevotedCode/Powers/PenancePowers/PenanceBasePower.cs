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

        Creature? target = cardPlay.Target;
        // Preserve the previously proposed random-target behavior of the new Mournful Ringing.
        // Do not broaden the existing self-targeting rules for other manual activation cards.
        if (cardPlay.Card is MournfulRinging && target == Owner)
            target = null;
        if (RequiresEnemy)
        {
            if (target == null)
                target = FindRandomEnemy(Owner);
            if (target == null || target == Owner)
                return;
        }
        await ResolveTriggers(choiceContext, target, cardPlay.Card);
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
            var recipient = target;
            if (power.RequiresEnemy)
            {
                if (recipient == null)
                    recipient = FindRandomEnemy(owner);
                if (recipient == null || owner.CombatState?.HittableEnemies.Contains(recipient) != true)
                    continue;
            }
            await power.ResolveTriggers(context, recipient, source);
        }
    }

    private static Creature? FindRandomEnemy(Creature owner)
    {
        var enemies = owner.CombatState?.HittableEnemies;
        if (owner.Player == null || enemies == null || enemies.Count == 0)
            return null;
        return owner.Player.RunState.Rng.CombatTargets.NextItem<Creature>(enemies);
    }

    private async Task ResolveTriggers(PlayerChoiceContext context, Creature? target, CardModel? source)
    {
        if (Owner.Player == null || Amount <= 0 || !Owner.Powers.Contains(this))
            return;
        int triggers = Owner.GetPowerAmount<PenanceTriggerPower>() + 1;
        for (int i = 0; i < triggers; i++)
        {
            if (Amount <= 0 || !Owner.Powers.Contains(this))
                break;
            Flash();
            await ResolveReward(context, target, source);

            // Atonement: heal per individual resolution, including Judgement repeats.
            int heal = Owner.GetPowerAmount<PenanceHealPower>();
            if (heal > 0)
                await CreatureCmd.Heal(Owner, heal);

            // Consume one Penance stack exactly as in the original Powers.
            bool last = Amount <= 1;
            if (last)
                await PowerCmd.Remove(this);
            else
                await PowerCmd.ModifyAmount(context, this, -1, Owner, source);

            // Notify only on actual reward resolution, including the final consumed stack.
            await NotifyResolved(context, Owner);
            if (last)
                break;
        }
    }

    // No historical counters, global events, or stack-change heuristics. The custom
    // mechanic knows exactly when it has resolved a reward, and notifies its consumers.
    private static async Task NotifyResolved(PlayerChoiceContext context, Creature owner)
    {
        var state = owner.Player?.PlayerCombatState;
        if (state == null || owner.CombatState == null)
            return;
        foreach (var card in state.AllCards.OfType<MarchOfSorrows>().ToArray())
            card.OnPenanceResolved();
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
