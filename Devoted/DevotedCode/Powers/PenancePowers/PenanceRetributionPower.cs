using Devoted.DevotedCode.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Powers.PenancePowers;

public class PenanceRetributionPower : PenanceBasePower
{
    protected override bool RequiresEnemy => true;

    protected override async Task ResolveReward(PlayerChoiceContext context, Creature? target, CardModel? source)
    {
        await CreatureCmd.Damage(context, target!, (decimal)Amount,
            ValueProp.Unpowered | ValueProp.SkipHurtAnim, Owner);
    }
}
