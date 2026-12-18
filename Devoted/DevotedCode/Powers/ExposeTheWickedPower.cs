using Devoted.DevotedCode.Powers.PenancePowers;
using Devoted.DevotedCode.Cards.Rare;
using Devoted.DevotedCode.Keywords;
using Devoted.DevotedCode.Powers.ChimePowers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Powers;

public class ExposeTheWickedPower : DevotedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool AllowNegative => false;

    private List<Creature>? _marks;
    private Dictionary<CardModel, HashSet<Creature>>? _hits;
    internal void Mark(Creature target)
    {
        _marks ??= new();
        if (!_marks.Contains(target)) _marks.Add(target);
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Type == CardType.Attack && cardPlay.Card.Owner.Creature != Owner)
            (_hits ??= new())[cardPlay.Card] = new();
        return Task.CompletedTask;
    }
    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (cardSource != null && cardSource.Type == CardType.Attack && cardSource.Owner.Creature != Owner &&
            dealer == cardSource.Owner.Creature && props.IsPoweredAttack() && _marks?.Contains(target) == true &&
            _hits != null && _hits.TryGetValue(cardSource, out var hits))
            hits.Add(target);
        return Task.CompletedTask;
    }
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_marks == null || cardPlay.Card.Type != CardType.Attack || cardPlay.Card.Owner.Creature == Owner) return;
        var hitTargets = new HashSet<Creature>();
        if (_hits != null && _hits.Remove(cardPlay.Card, out var recorded)) hitTargets.UnionWith(recorded);
        if (cardPlay.Target != null && _marks.Contains(cardPlay.Target)) hitTargets.Add(cardPlay.Target);
        foreach (var marked in _marks.Where(hitTargets.Contains).ToArray())
        {
            if (marked.IsAlive && !marked.Powers.OfType<ExposeTheWickedMarkPower>().Any(p => p.Applier == Owner))
                continue;
            Flash();
            await PenanceBasePower.Trigger(choiceContext, Owner, marked, cardPlay.Card);
        }
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player) await PowerCmd.Remove(this);
    }
}
