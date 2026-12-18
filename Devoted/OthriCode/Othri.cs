using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Devoted.OthriCode.Relics;
using MegaCrit.Sts2.Core.Models;

namespace Devoted.OthriCode;

public sealed class Othri : CustomAncientModel
{
    public override bool IsValidForAct(ActModel act) => act.ActNumber() == 2;

    public override string CustomScenePath => "res://Othri/scenes/othri.tscn";
    public override string CustomMapIconPath => "res://Othri/images/map/othri.png";
    public override string CustomMapIconOutlinePath => "res://Othri/images/map/othri_outline.png";
    public override string CustomRunHistoryIconPath => CustomMapIconPath;
    public override string CustomRunHistoryIconOutlinePath => CustomMapIconOutlinePath;

    protected override OptionPools MakeOptionPools => new(
        MakePool(AncientOption<HeadwaterFlask>(), AncientOption<RiverStone>(),
            AncientOption<Bankstone>(), AncientOption<Undertow>(), AncientOption<ScouringCurrent>()),
        MakePool(AncientOption<SiltJar>(), AncientOption<BentReed>()),
        MakePool(AncientOption<RiverChart>(), AncientOption<DredgingHook>(),
            AncientOption<RiverbedGold>(), AncientOption<LowWaterMark>()));

    public override List<(string, string)> Localization =>
    [
        ("title", "Othri"),
        ("epithet", "The River Worn"),
        ("pages.INITIAL.description", "Othri spreads three gifts on the stones beside you."),
        ("pages.DONE.description", "Othri turns back to the river."),
        ("talk.firstVisitEver.0-0.ancient", "Sit a while. Give the water a chance to get past you."),
        ("talk.ANY.0-0r.ancient", "I found these where the river bends. Take whichever you can use."),
        ("talk.ANY.1-0r.ancient", "The bank was farther out when you last came by. Watch your step."),
        ("talk.DEVOTED-DEVOTED.0-0.ancient", "Mind the bank. You'll lose that candle if you get any closer."),
        ("talk.DEVOTED-DEVOTED.0-0.next", "Continue"),
        ("talk.DEVOTED-DEVOTED.0-1.char", "I only need a place to set it while I fill my flask."),
        ("talk.DEVOTED-DEVOTED.0-1.next", "Continue"),
        ("talk.DEVOTED-DEVOTED.0-2.ancient", "Here. This stone's been flat since before the bridge washed out.")
    ];
}
