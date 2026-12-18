using BaseLib.Utils;
using Devoted.DevotedCode.Character;
using Devoted.DevotedCode.Keywords;
using Devoted.DevotedCode.Powers.ChimePowers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Cards.Rare;


[Pool(typeof(DevotedCardPool))]
public class TollingHour() : DevotedCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{

    protected override HashSet<CardTag> CanonicalTags => [MyCustomEnums.TollTriggers];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [ MyCustomEnums.Toll ];

    private const int TotalTolls = 4;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("TollTriggers", TotalTolls), new DynamicVar("AdditionalTolls", TotalTolls - 1)];
    
    // The shared Chime listener resolves the full count after play.
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) => Task.CompletedTask;

    protected override void OnUpgrade()
    {
        DynamicVars["TollTriggers"].UpgradeValueBy(1m);
        DynamicVars["AdditionalTolls"].UpgradeValueBy(1m);
    }
}
