using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.OthriCode.Cards;

public sealed class ChangeCourse() : OthriCard(0, CardType.Skill, TargetType.Self)
{
    public override List<(string, string)> Localization => new CardLoc("Change Course",
        "Put up to {Cards:diff()} cards from your [gold]Hand[/gold] on the bottom of your [gold]Draw Pile[/gold]. Draw that many cards. Gain {Block:diff()} [gold]Block[/gold] for each card moved.",
        ("selectionScreenPrompt", "Choose up to {Amount} cards to put on the bottom of your [gold]Draw Pile[/gold]."));

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(2), new BlockVar(4, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (PileType.Hand.GetPile(Owner).Cards.Count == 0)
            return;

        var prefs = new CardSelectorPrefs(new LocString("cards", $"{Id.Entry}.selectionScreenPrompt"),
            0, DynamicVars.Cards.IntValue);
        var selected = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, null, this)).ToArray();
        var moved = await CardPileCmd.Add(selected, PileType.Draw, CardPilePosition.Bottom);
        int count = moved.Count(result => result.success);
        if (count == 0)
            return;

        await CardPileCmd.Draw(choiceContext, count, Owner);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.BaseValue * count, DynamicVars.Block.Props, cardPlay);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2);
}
