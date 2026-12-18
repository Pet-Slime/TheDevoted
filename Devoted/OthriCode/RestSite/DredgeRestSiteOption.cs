using BaseLib.Abstracts;
using Devoted.OthriCode.Relics;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;

namespace Devoted.OthriCode.RestSite;

internal sealed class DredgeRestSiteOption(Player owner, DredgingHook hook) : CustomRestSiteOption(owner)
{
    public override string OptionId => "DEVOTED_DREDGE";
    public override string CustomIconPath => "res://Othri/images/rest_site/dredge.png";
    public override bool IsEnabled => hook.HasFullBatch && !hook.HasUsedDredgeThisAct;

    public override LocString Description
    {
        get
        {
            if (hook.HasUsedDredgeThisAct)
                return new LocString("rest_site_ui", "OPTION_DEVOTED_DREDGE.used");

            return new LocString("rest_site_ui", hook.HasFullBatch
                ? "OPTION_DEVOTED_DREDGE.description" : "OPTION_DEVOTED_DREDGE.descriptionDisabled");
        }
    }

    public override Task<bool> OnSelect() => hook.Dredge();
}
