using Devoted.DevotedCode.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Powers.PenancePowers;

public class PenanceDrawPower : PenanceBasePower
{
    protected override async Task ResolveReward(PlayerChoiceContext context, Creature? target, CardModel? source)
    {
        await PowerCmd.Apply<DrawCardsNextTurnPower>(context, Owner, Amount, Owner, source);
    }
}
