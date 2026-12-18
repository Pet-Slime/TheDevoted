using Devoted.DevotedCode.Keywords;
using Devoted.DevotedCode.Character;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Devoted.DevotedCode.Powers.ChimePowers;




public class ChimeRenewalPlusPower: DevotedPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeHandDraw(
        Player player,
        PlayerChoiceContext choiceContext,
        ICombatState combatState)
    {
        ChimeRenewalPlusPower renewalPower = this;
        if (player != renewalPower.Owner.Player)
            return;
        for (int i = 0; i < renewalPower.Amount; ++i)
        {
            var card = CardFactory.GetDistinctForCombat(player, ModelDb.CardPool<DevotedCardPool>().GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint).Where<CardModel>((Func<CardModel, bool>) (c => c.Tags.Contains(MyCustomEnums.ChimeCard))), 1, player.RunState.Rng.CombatCardGeneration).FirstOrDefault<CardModel>();
            if (card != null)
            {
                CardCmd.Upgrade(card);
                CardPileAddResult combat = await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, renewalPower.Owner.Player);
            }
        }
    }
}
