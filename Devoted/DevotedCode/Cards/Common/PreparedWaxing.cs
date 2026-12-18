using BaseLib.Utils;
using Devoted.DevotedCode.Character;
using Devoted.DevotedCode.Keywords;
using Devoted.DevotedCode.Powers.FaithPowers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Cards.Common;

 
[Pool(typeof(DevotedCardPool))]
public class PreparedWaxing() : DevotedCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8, ValueProp.Move)];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust), HoverTipFactory.FromKeyword(MyCustomEnums.Waxed)];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        PreparedWaxing cardSource = this;

        await CommonActions.CardBlock(this, cardPlay);
        await CreatureCmd.TriggerAnim(
            cardSource.Owner.Creature,
            "Cast",
            cardSource.Owner.Character.CastAnimDelay);

        var drawPile = PileType.Draw.GetPile(cardSource.Owner).Cards;

        if (drawPile.Count == 0)
            return;

        List<CardModel> validWaxTargets = new();

        foreach (CardModel c in drawPile)
        {

            if (!Waxed.IsValidWaxTarget(c))
                continue;

            validWaxTargets.Add(c);
        }

        if (validWaxTargets.Count == 0)
            return;

        IReadOnlyList<CardModel> items = validWaxTargets;

        CardModel card = (await CardSelectCmd.FromSimpleGrid(
            choiceContext,
            items,
            cardSource.Owner,
            new CardSelectorPrefs(Waxed.SelectionPrompt, 1)
        )).FirstOrDefault()!;

        if (card == null)
            return;

        Waxed.Apply(card);
        CardCmd.Preview(card);
    }

    protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(3M);

    
}
