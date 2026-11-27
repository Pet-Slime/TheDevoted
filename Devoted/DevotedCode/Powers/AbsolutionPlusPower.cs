using Devoted.DevotedCode.Keywords;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Devoted.DevotedCode.Powers;

public class AbsolutionPlusPower : DevotedPower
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
        if (!PileType.Hand.GetPile(player).Cards.Any(Waxed.IsPlayableWaxTarget))
            return;

        var prefs = new CardSelectorPrefs(new LocString("powers", "DEVOTED-ABSOLUTION_PLUS_POWER.selectionPrompt"), 1);
        var selected = (await CardSelectCmd.FromHand(context, player, prefs,
            (Func<CardModel, bool>)Waxed.IsPlayableWaxTarget, this)).FirstOrDefault();
        if (selected == null || !Waxed.IsPlayableWaxTarget(selected))
            return;

        Flash();
        Waxed.Apply(selected);
        if (Amount <= 1)
            await PowerCmd.Remove(this);
        else
            await PowerCmd.ModifyAmount(context, this, -1, Owner, null);
    }
}
