using System.Collections;
using UnityEngine;

public class GuardState : BaseState
{
    public GuardState(FSMComponent ownerFSMCompoent) : base(ownerFSMCompoent)
    {
        stateName = "Guard";
        stateType = StateType.GuardState;
    }
}
