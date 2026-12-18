using Devoted.DevotedCode.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Powers.ChimePowers;

  
public class ChimeRetributionPower: ChimeBasePower
{
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(1, ValueProp.Move)];
    

    protected override async Task ResolveChimeEffect(PlayerChoiceContext choiceContext)
    {
        ChimeRetributionPower power = this;
        if (Owner.Player is not { } player || Owner.CombatState is not { } combat) return;
        var target = player.RunState.Rng.CombatTargets.NextItem<Creature>(combat.HittableEnemies);
        if (target == null)
            return;
        power.Flash();
        VfxCmd.PlayOnCreatureCenter(target, "vfx/vfx_attack_blunt");
        
        
        IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage(choiceContext, target, (Decimal)power.Amount, ValueProp.Unpowered | ValueProp.SkipHurtAnim, power.Owner);
        

    }
}
