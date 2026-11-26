using Devoted.DevotedCode.Keywords;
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

namespace Devoted.DevotedCode.Powers.VowPowers;

  
public class VowOfAshPower : DevotedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override bool AllowNegative => false;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar("SelfDamage", 4M, ValueProp.Unpowered)];
    
    
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        VowOfAshPower vow = this;
        if (cardPlay.Card.Owner.Creature != vow.Owner || cardPlay.Card == null || cardPlay.Card.Tags.Contains(MyCustomEnums.VowOfAsh))
            return;
        vow.Flash();

        if (cardPlay.Card.Type == CardType.Attack)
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
        VowOfAshPower power = this;
        if (side != CombatSide.Enemy)
            return;
        await PowerCmd.Decrement((PowerModel) power);
    }
    
    


}