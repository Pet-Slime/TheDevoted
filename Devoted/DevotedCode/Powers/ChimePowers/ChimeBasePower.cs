using BaseLib.Extensions;
using Devoted.DevotedCode.Keywords;
using Devoted.DevotedCode.Powers.FaithPowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Powers.ChimePowers;

public abstract class ChimeBasePower : DevotedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // Only trigger from this power's owner, or from a card owner with Choir.
        if (!CardTriggers(cardPlay, Owner))
            return;

        // Resonance makes the card owner's ordinary plays trigger Chime as well.
        // Do not add the Toll keyword or duplicate existing Toll activations.
        bool isToll = cardPlay.Card.Keywords.Contains(MyCustomEnums.Toll);
        if (!isToll && !cardPlay.Card.Owner.HasPower<EternalResonancePower>())
            return;

        int triggers = isToll ? GetTollTriggerCount(cardPlay.Card) : 1;

        for (int i = 0; i < triggers; i++)
        {
            await TriggerDirectly(choiceContext);
        }
    }

    private static bool CardTriggers(CardPlay cardPlay, Creature chimeOwner)
    {
        // The card owner can trigger their own Chime effects.
        if (cardPlay.Card.Owner == chimeOwner.Player)
            return true;

        // Choir retains its existing sharing rule for eligible card plays.
        if (cardPlay.Card.Owner.HasPower<ChoirPower>())
            return true;

        return false;
    }

    private static int GetTollTriggerCount(CardModel card)
    {
        if (!card.Tags.Contains(MyCustomEnums.TollTriggers))
            return 1;

        return card.DynamicVars["TollTriggers"].IntValue;
    }

    // Both card plays and direct activations (e.g. Candle Vigil) use this path.
    internal async Task TriggerDirectly(PlayerChoiceContext choiceContext)
    {
        if (!Owner.IsAlive || Amount <= 0 || !Owner.Powers.Contains(this)) return;
        if ((this is ChimeRetributionPower or ChimeRuinPower) &&
            Owner.CombatState?.HittableEnemies.Count is not > 0) return;
        await ResolveChimeEffect(choiceContext);

        if (Owner.IsAlive && Owner.GetPowerAmount<EternalResonancePower>() > 0)
            await PowerCmd.Apply<FaithPower>(choiceContext, Owner, 1M, Owner, null);
    }

    protected abstract Task ResolveChimeEffect(PlayerChoiceContext choiceContext);
}
