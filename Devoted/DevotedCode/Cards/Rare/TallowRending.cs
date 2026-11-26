using BaseLib.Utils;
using Devoted.DevotedCode.Character;
using Devoted.DevotedCode.Keywords;
using Devoted.DevotedCode.Powers.PenancePowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Cards.Rare;


[Pool(typeof(DevotedCardPool))]
public class TallowRending() : DevotedCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        
        new DamageVar(5M, ValueProp.Move),
        new CalculationBaseVar(1M),
        new CalculationExtraVar(1M),
        new CalculatedVar("CalculatedHits").WithMultiplier((Func<CardModel, Creature, Decimal>) ((card, _) => (Decimal) TallowRending.GetStatuses(card.Owner).Count<CardModel>()))
    
    
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust), HoverTipFactory.FromKeyword(MyCustomEnums.Waxed)];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        TallowRending card1 = this;
        List<CardModel> list = TallowRending.GetStatuses(card1.Owner).ToList<CardModel>();
        int statusCount = (int) ((CalculatedVar) card1.DynamicVars["CalculatedHits"]).Calculate(cardPlay.Target);
        foreach (CardModel card2 in list)
            await CardCmd.Exhaust(choiceContext, card2);
        AttackCommand attackCommand = await DamageCmd.Attack(card1.DynamicVars.Damage.BaseValue).WithHitCount(statusCount).FromCard((CardModel) card1, cardPlay).TargetingRandomOpponents(card1.CombatState).WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3").Execute(choiceContext);
        
    }

    private static IEnumerable<CardModel> GetStatuses(Player owner)
    {
        return owner.PlayerCombatState.AllCards.Where<CardModel>((Func<CardModel, bool>) (c => c.Keywords.Contains(MyCustomEnums.Waxed) && c.Pile.Type != PileType.Exhaust));
    }


    protected override void OnUpgrade() => this.DynamicVars.CalculationBase.UpgradeValueBy(1M);
}