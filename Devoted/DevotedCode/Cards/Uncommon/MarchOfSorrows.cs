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
public class MarchOfSorrows() : DevotedCard(6, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(24M, ValueProp.Move)];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [MyCustomEnums.Toll];

    // Keep the count on the owner, never on a particular copy of the card.
    private static readonly SpireField<PlayerCombatState, (int Turn, int Round, CombatSide Side, int Count)> Resolved =
        new(() => default);

    private static int CountThisTurn(PlayerCombatState state, ICombatState combat)
    {
        var entry = Resolved.Get(state);
        return entry.Turn == state.TurnNumber && entry.Round == combat.RoundNumber &&
               entry.Side == combat.CurrentSide ? entry.Count : 0;
    }

    internal static void RecordResolution(PlayerCombatState state, ICombatState combat)
    {
        Resolved.Set(state, (state.TurnNumber, combat.RoundNumber, combat.CurrentSide,
            CountThisTurn(state, combat) + 1));
        foreach (var card in state.AllCards.OfType<MarchOfSorrows>().ToArray())
            card.InvokeEnergyCostChanged();
    }

    // Like Coda, calculate from the current turn on demand, including late and cloned cards.
    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card != this || originalCost <= 0 || Owner.PlayerCombatState is not { } state ||
            CombatState is not { } combat) return false;
        modifiedCost = Math.Max(0m, originalCost - CountThisTurn(state, combat));
        return modifiedCost != originalCost;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3M);
}
