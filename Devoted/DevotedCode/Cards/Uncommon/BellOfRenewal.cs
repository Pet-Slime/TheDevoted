using BaseLib.Utils;
using Devoted.DevotedCode.Cards.Rare;
using Devoted.DevotedCode.Character;
using Devoted.DevotedCode.Keywords;
using Devoted.DevotedCode.Powers.ChimePowers;
using Devoted.DevotedCode.Powers.PenancePowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Devoted.DevotedCode.Cards.Uncommon;





[Pool(typeof(DevotedCardPool))]
public class BellOfRenewal() : DevotedCard(3, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    
    protected override HashSet<CardTag> CanonicalTags => [MyCustomEnums.ChimeCard];    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [ MyCustomEnums.Toll ];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ChimeRenewalPower>(1M)];
    


    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        BellOfRenewal cardSource = this;
        await CreatureCmd.TriggerAnim(cardSource.Owner.Creature, "Cast", cardSource.Owner.Character.CastAnimDelay);
        if (cardSource.IsUpgraded)
        {
            ChimeRenewalPlusPower renewalPower = (await PowerCmd.Apply<ChimeRenewalPlusPower>(choiceContext,
                cardSource.Owner.Creature, cardSource.DynamicVars["ChimeRenewalPower"].BaseValue,
                cardSource.Owner.Creature, (CardModel)cardSource))!;
        }
        else
        {
            ChimeRenewalPower renewalPower = (await PowerCmd.Apply<ChimeRenewalPower>(choiceContext,
                cardSource.Owner.Creature, cardSource.DynamicVars["ChimeRenewalPower"].BaseValue,
                cardSource.Owner.Creature, (CardModel)cardSource))!;
        }
    }



    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);
}
