using BaseLib.Abstracts;
using BaseLib.Extensions;
using Devoted.OthriCode.Patches;
using Devoted.OthriCode.RestSite;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace Devoted.OthriCode.Relics;

public sealed class DredgingHook : OthriRelic
{
    internal const int BatchSize = 3;
    private List<SerializableCard> _dredgedOffers = [];

    public DredgingHook()
    {
        this.AddCustomAncientSpawnCondition(ancient => ancient.Owner == null || DredgingRewardPatch.CanTrackPicks);
    }

    [SavedProperty]
    public List<SerializableCard> DredgedOffers
    {
        get => _dredgedOffers;
        private set
        {
            AssertMutable();
            _dredgedOffers = new List<SerializableCard>(value);
            RefreshCardCount();
        }
    }

    [SavedProperty]
    public int LastActDredged { get; private set; }

    public override bool ShowCounter => IsMutable;
    public override int DisplayAmount => _dredgedOffers.Count;
    internal bool HasUsedDredgeThisAct => LastActDredged == Owner.RunState.CurrentActIndex + 1;
    internal bool HasFullBatch => _dredgedOffers.Count >= BatchSize;

    public override List<(string, string)> Localization => new RelicLoc("Dredging Hook",
        "Whenever you skip a card reward, save its cards. Once per act, you may [gold]Dredge[/gold] at a [gold]Rest Site[/gold] to recover saved cards and remove a card from your [gold]Deck[/gold].",
        string.Empty,
        ("selectionScreenPrompt", "Choose up to [blue]1[/blue] card. The remaining cards will be permanently lost."));

    protected override void AfterCloned()
    {
        base.AfterCloned();
        _dredgedOffers = new List<SerializableCard>(_dredgedOffers);
    }

    internal void RecordSkippedReward(IEnumerable<CardModel> cards)
    {
        var snapshots = cards.Select(card => card.ToSerializable()).ToList();
        if (snapshots.Count == 0)
            return;

        _dredgedOffers.AddRange(snapshots);
        RefreshCardCount();
    }

    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player != Owner)
            return false;

        options.Add(new DredgeRestSiteOption(player, this));
        return true;
    }

    internal async Task<bool> Dredge()
    {
        if (!HasFullBatch || HasUsedDredgeThisAct)
            return false;

        int batchCount = _dredgedOffers.Count / BatchSize;
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 0, 1)
        {
            RequireManualConfirmation = true
        };
        var context = new BlockingPlayerChoiceContext();
        LastActDredged = Owner.RunState.CurrentActIndex + 1;
        Flash();
        for (int i = 0; i < batchCount; i++)
        {
            var batch = _dredgedOffers.Take(BatchSize).ToArray();
            var previews = batch.Select(CreatePreview).ToArray();
            var selected = (await CardSelectCmd.FromSimpleGrid(context, previews, Owner, prefs)).FirstOrDefault();
            if (selected != null)
            {
                int index = Array.IndexOf(previews, selected);
                var card = Owner.RunState.LoadCard(batch[index], Owner);
                CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(card, PileType.Deck));
            }

            _dredgedOffers.RemoveRange(0, BatchSize);
            RefreshCardCount();
        }

        if (Owner.Deck.Cards.Any(card => card.IsRemovable))
        {
            var removePrefs = new CardSelectorPrefs(CardSelectorPrefs.RemoveSelectionPrompt, 0, 1);
            var card = (await CardSelectCmd.FromDeckForRemoval(Owner, removePrefs)).FirstOrDefault();
            if (card != null)
                await CardPileCmd.RemoveFromDeck(card);
        }
        return true;
    }

    private CardModel CreatePreview(SerializableCard snapshot)
    {
        var card = CardModel.FromSerializable(snapshot);
        card.Owner = Owner;
        return card;
    }

    private void RefreshCardCount()
    {
        InvokeDisplayAmountChanged();
    }
}
