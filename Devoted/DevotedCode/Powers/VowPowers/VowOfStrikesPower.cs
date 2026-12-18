using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Powers.VowPowers;

  
public class VowOfStrikesPower : DevotedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override bool AllowNegative => false;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar("SelfDamage", 5M, ValueProp.Unpowered)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.ReplayStatic)];
    
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        VowOfStrikesPower vow = this;
        if (cardPlay.Card.Owner.Creature != vow.Owner || cardPlay.Card is global::Devoted.DevotedCode.Cards.Rare.VotiveStrike)
            return;
        vow.Flash();

        if (cardPlay.Card.Tags.Contains(CardTag.Strike))
        {
            cardPlay.Card.BaseReplayCount += 1;
            CardCmd.Preview(cardPlay.Card);
        }
        else
        {
            DamageVar dynamicVar = (DamageVar) vow.DynamicVars["SelfDamage"];
            IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage(choiceContext, vow.Owner, dynamicVar.BaseValue, dynamicVar.Props, vow.Owner);
        }
    }
    
    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        VowOfStrikesPower power = this;
        if (side != CombatSide.Enemy)
            return;
        await PowerCmd.Decrement((PowerModel) power);
    }

}
