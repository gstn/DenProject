using System.Collections;
using UnityEngine;

public class MoveState : BaseState
{
    public MoveState(FSMComponent ownerFSMCompoent) : base(ownerFSMCompoent)
    {
        stateName = "Move";
    }
}
