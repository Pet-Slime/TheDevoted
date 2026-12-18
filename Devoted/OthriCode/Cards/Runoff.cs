using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.OthriCode.Cards;

public sealed class Runoff() : OthriCard(2, CardType.Attack, TargetType.AnyEnemy)
{
    public override List<(string, string)> Localization => new CardLoc(
        "Runoff", "Deal {Damage:diff()} damage.\nALL other copies of [gold]Runoff[/gold] cost {Energy:energyIcons()} less this combat.");

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(11, ValueProp.Move), new EnergyVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);

        if (Owner.PlayerCombatState is not { } combat)
            return;

        foreach (var copy in combat.AllCards.OfType<Runoff>().Where(card => card != this).ToArray())
        {
            copy.EnergyCost.AddThisCombat(-DynamicVars.Energy.IntValue);
            copy.InvokeEnergyCostChanged();
        }
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4);
}
