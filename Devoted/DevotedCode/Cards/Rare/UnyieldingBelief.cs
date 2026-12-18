using MegaCrit.Sts2.Core.Hooks;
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
public class UnyieldingBelief() : DevotedCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(12M, ValueProp.Move), new CalculationExtraVar(2M), new TotalBlockVar()];

    private sealed class TotalBlockVar() : DynamicVar("CalculatedBlock", 0M)
    {
        public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
        {
            // GainBlockInternal truncates at the end of each gain, before they are added.
            decimal Preview(decimal value) => runGlobalHooks && card.CombatState is { } combat
                ? decimal.Truncate(Hook.ModifyBlock(combat, card.Owner.Creature, value, ValueProp.Move, card, null, out _))
                : value;
            decimal extra = Bonus(card);
            PreviewValue = Preview(card.DynamicVars.Block.BaseValue) + (extra > 0 ? Preview(extra) : 0M);
        }
    }

    public override bool GainsBlock => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<FaithPower>(), HoverTipFactory.FromPower<ZealPower>()];
    private static decimal Bonus(CardModel card)
    {
        if (!card.IsMutable || card.Owner?.Creature == null) return 0M;
        var creature = card.Owner.Creature;
        return card.DynamicVars.CalculationExtra.BaseValue * Math.Max(0M, FaithPower.GetCompletedCycles(creature) + creature.GetPowerAmount<ZealPower>());
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        decimal extra = Bonus(this);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        if (extra > 0)
            await CreatureCmd.GainBlock(Owner.Creature, extra, ValueProp.Move, cardPlay);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(4M);
}
