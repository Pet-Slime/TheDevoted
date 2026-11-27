using MegaCrit.Sts2.Core.Entities.Powers;

namespace Devoted.DevotedCode.Powers.ChimePowers;

public class EternalResonancePower : DevotedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool AllowNegative => false;
}
