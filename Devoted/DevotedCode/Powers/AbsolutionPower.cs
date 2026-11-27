using Devoted.DevotedCode.Cards.Rare;
using Devoted.DevotedCode.Keywords;
using Devoted.DevotedCode.Powers.ChimePowers;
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

namespace Devoted.DevotedCode.Powers;

public class AbsolutionPower : DevotedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(MyCustomEnums.Waxed)];
    internal async Task WaxForActivation(PlayerChoiceContext context)
    {
        if (Owner.Player == null || !Owner.IsAlive || Amount <= 0)
            return;
        var player = Owner.Player;
        var eligible = PileType.Hand.GetPile(player).Cards.Where(Waxed.IsPlayableWaxTarget).ToArray();
        // Retain the stack if no eligible target exists, as in the prior target check.
        if (eligible.Length == 0)
            return;
        var selected = player.RunState.Rng.CombatCardSelection.NextItem<CardModel>(eligible);
        if (selected == null)
            return;
        Flash();
        Waxed.Apply(selected);
        if (Amount <= 1)
            await PowerCmd.Remove(this);
        else
            await PowerCmd.ModifyAmount(context, this, -1, Owner, null);
    }
}
