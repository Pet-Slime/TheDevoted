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

namespace Devoted.DevotedCode.Cards.Uncommon;

[Pool(typeof(DevotedCardPool))]
public class Emberlash() : DevotedCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(StartingDamage, ValueProp.Move), new DynamicVar("Increase", 3M)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [MyCustomEnums.Waxed];

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }

    private const decimal StartingDamage = 9M;
    private decimal _extraDamageFromExhausts;

    private decimal ExtraDamageFromExhausts
    {
        get => _extraDamageFromExhausts;
        set
        {
            AssertMutable();
            _extraDamageFromExhausts = value;
        }
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card != this || CombatState == null || !CombatManager.Instance.IsInProgress)
            return;
        var combat = CombatState;
        decimal increase = DynamicVars["Increase"].BaseValue;
        ExtraDamageFromExhausts += increase;
        DynamicVars.Damage.BaseValue += increase;
        foreach (var ally in combat.PlayerCreatures.Where(c => c.IsAlive && c.IsPlayer && c.Player != null && c.Player != Owner).ToArray())
        {
            var player = ally.Player!;
            var copy = combat.CreateCard<Emberlash>(player);
            if (IsUpgraded)
                CardCmd.Upgrade(copy);
            copy.ExtraDamageFromExhausts = ExtraDamageFromExhausts;
            copy.DynamicVars.Damage.BaseValue = DynamicVars.Damage.BaseValue;
            // Fresh model with canonical Waxed keyword, and unused Wax state.
            Waxed.IsWax.Set(copy, false);
            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Discard, player);
        }
    }

    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        DynamicVars.Damage.BaseValue = StartingDamage + ExtraDamageFromExhausts;
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3M);
}
