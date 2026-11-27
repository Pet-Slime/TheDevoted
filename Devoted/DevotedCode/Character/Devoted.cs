using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Devoted.DevotedCode.Cards.Basic;
using Devoted.DevotedCode.Cards.Common;
using Devoted.DevotedCode.Cards.Uncommon;
using Devoted.DevotedCode.Extensions;
using Devoted.DevotedCode.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Devoted.DevotedCode.Character;



public class Devoted : PlaceholderCharacterModel
{
    public const string CharacterId = "Devoted";

    public static readonly Color Color = new("FAF1B9");

    public override Color EnergyLabelOutlineColor => new("725C37");

    public override Color NameColor => Color;

    public override Color MapDrawingColor => new("F4F1E8");
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 80;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeDevoted>(),
        ModelDb.Card<StrikeDevoted>(),
        ModelDb.Card<StrikeDevoted>(),
        ModelDb.Card<StrikeDevoted>(),
        ModelDb.Card<StrikeDevoted>(),
        ModelDb.Card<DefendDevoted>(),
        ModelDb.Card<DefendDevoted>(),
        ModelDb.Card<DefendDevoted>(),
        ModelDb.Card<TestOfFaith>(),
        ModelDb.Card<WoundCare>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<FlameOfHope>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<DevotedCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<DevotedRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<DevotedPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_devote.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_devote.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_devote_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_devote.png".CharacterUiPath();
    
    public override string CustomEnergyCounterPath => "devoted_energy_counter.tscn".CharacterUiEnergyPath();
    
    public override string CustomVisualPath =>
        "devoted.tscn".CharacterVisualPath();
    
    public override string CustomCharacterSelectBg =>
        "devoted_select_bg.tscn".CharacterSelectBgPath();
    
    public override string CustomCharacterSelectTransitionPath =>
        $"{MainFile.ResPath}/materials/transitions/devoted_transition_mat.tres";
}