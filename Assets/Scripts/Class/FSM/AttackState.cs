using System.Collections;
using UnityEngine;

public class AttackState : BaseState
{
    public AttackState(FSMComponent ownerFSMCompoent) : base(ownerFSMCompoent)
    {
        stateName = "Attack";
    }

    public override void OnPoped()
    {
        base.OnPoped();
    }

    public override void OnPushed()
    {
        base.OnPushed();
        BaseCharacter ownerCharacter = ownerStateComponent.GetOwner();
        AttackComponent ownerAttackComponent = ownerCharacter.GetAttackComponent();

    }
}
