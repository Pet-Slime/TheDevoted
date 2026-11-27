using BaseLib.Utils;
using Devoted.DevotedCode.Character;
using Devoted.DevotedCode.Keywords;
using Devoted.DevotedCode.Powers;
using Devoted.DevotedCode.Powers.FaithPowers;
using Devoted.DevotedCode.Powers.PenancePowers;
using Devoted.DevotedCode.Powers.ChimePowers;
using Devoted.DevotedCode.Powers.VowPowers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devoted.DevotedCode.Cards.Rare;

[Pool(typeof(DevotedCardPool))]
public class MartyrsTestament() : DevotedCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    private const int StartingBlock = 1;
    private int _currentBlock = StartingBlock;
    private int _increasedBlock;

    [SavedProperty]
    public int CurrentBlock
    {
        get => _currentBlock;
        set
        {
            AssertMutable();
            _currentBlock = value;
            DynamicVars.Block.BaseValue = value;
        }
    }

    [SavedProperty]
    public int IncreasedBlock
    {
        get => _increasedBlock;
        set
        {
            AssertMutable();
            _increasedBlock = value;
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(CurrentBlock, ValueProp.Move), new PowerVar<MartyrsTestamentPower>(1M)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
        var power = await PowerCmd.Apply<MartyrsTestamentPower>(choiceContext, Owner.Creature,
            DynamicVars["MartyrsTestamentPower"].BaseValue, Owner.Creature, this);
        if (power != null)
            power.CardInstance = this;
    }

    internal void IncreaseBlock(int amount)
    {
        IncreasedBlock += amount;
        if (DeckVersion is MartyrsTestament deckVersion)
            deckVersion.IncreaseBlock(amount);
        UpdateBlock();
    }

    private void UpdateBlock() => CurrentBlock = StartingBlock + IncreasedBlock;
    protected override void AfterDowngraded() => UpdateBlock();
    protected override void OnUpgrade() => DynamicVars["MartyrsTestamentPower"].UpgradeValueBy(1M);
}
