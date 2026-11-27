using Devoted.DevotedCode.Cards.Rare;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Devoted.DevotedCode.Powers;

public class MartyrsTestamentPower : DevotedPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    public override bool AllowNegative => false;

    private MartyrsTestament? _cardInstance;
    internal MartyrsTestament? CardInstance
    {
        get => _cardInstance;
        set
        {
            AssertMutable();
            _cardInstance = value;
        }
    }

    internal void OnPenanceResolved()
    {
        if (CardInstance == null || Amount <= 0)
            return;
        Flash();
        CardInstance.IncreaseBlock(Amount);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner))
            await PowerCmd.Remove(this);
    }
}
