using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace Devoted.OthriCode.Relics;

public sealed class ScouringCurrent : OthriRelic
{
    private bool _spent;

    public override List<(string, string)> Localization => new RelicLoc("Scouring Current",
        "The first time each combat you play an Attack targeting an enemy with [gold]Block[/gold], remove ALL of that enemy's [gold]Block[/gold] before the Attack resolves.",
        string.Empty);

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    public override Task BeforeCombatStart()
    {
        _spent = false;
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (_spent || cardPlay.Card.Owner != Owner || cardPlay.Card.Type != CardType.Attack ||
            cardPlay.Target is not { IsAlive: true, Block: > 0 } target || target.Side == Owner.Creature.Side)
            return;

        _spent = true;
        Flash();
        Status = RelicStatus.Disabled;
        await CreatureCmd.LoseBlock(new BlockingPlayerChoiceContext(), target, target.Block, Owner.Creature);
    }
}
