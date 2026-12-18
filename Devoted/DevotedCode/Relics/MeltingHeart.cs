using Devoted.DevotedCode.Character;
using BaseLib.Utils;
using Devoted.DevotedCode.Powers.FaithPowers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;

namespace Devoted.DevotedCode.Relics;

  
[Pool(typeof(DevotedRelicPool))]
public class MeltingHeart : DevotedRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SlipperyPower>(2M)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<SlipperyPower>()];
    
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        MeltingHeart relic = this;
        if (!participants.Contains<Creature>(relic.Owner.Creature) || relic.Owner.PlayerCombatState?.TurnNumber != 1)
            return;
        relic.Flash();
        await PowerCmd.Apply<SlipperyPower>((PlayerChoiceContext) new ThrowingPlayerChoiceContext(), relic.Owner.Creature, (Decimal) relic.DynamicVars["SlipperyPower"].IntValue, relic.Owner.Creature, null);
    }
}
