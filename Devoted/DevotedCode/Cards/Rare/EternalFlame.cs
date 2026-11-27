using BaseLib.Utils;
using Devoted.DevotedCode.Character;
using Devoted.DevotedCode.Keywords;
using Devoted.DevotedCode.Powers;
using Devoted.DevotedCode.Powers.FaithPowers;
using Devoted.DevotedCode.Powers.PenancePowers;
using Devoted.DevotedCode.Powers.ChimePowers;
using Devoted.DevotedCode.Powers.VowPowers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Cards.Rare;

[Pool(typeof(DevotedCardPool))]
public class EternalFlame() : DevotedCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VigorPower>(5M), new DynamicVar("WaxPerDevotion", 3M),
        new CalculationBaseVar(0M), new CalculationExtraVar(1M),
        new CalculatedVar("CalculatedDevotion").WithMultiplier((CardModel card, Creature? _) => DevotionGain(card))];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>(), HoverTipFactory.FromPower<DevotionPower>(), HoverTipFactory.FromKeyword(MyCustomEnums.Waxed)];

    private static decimal DevotionGain(CardModel card)
    {
        if (!card.IsMutable || card.Owner?.PlayerCombatState is not { } state)
            return 0M;
        int count = state.ExhaustPile.Cards.Count(c => c.Keywords.Contains(MyCustomEnums.Waxed));
        return count / card.DynamicVars["WaxPerDevotion"].IntValue;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<VigorPower>(choiceContext, Owner.Creature, DynamicVars["VigorPower"].BaseValue, Owner.Creature, this);
        decimal gain = ((CalculatedVar)DynamicVars["CalculatedDevotion"]).Calculate(cardPlay.Target);
        if (gain > 0)
            await PowerCmd.Apply<DevotionPower>(choiceContext, Owner.Creature, gain, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["VigorPower"].UpgradeValueBy(3M);
}
