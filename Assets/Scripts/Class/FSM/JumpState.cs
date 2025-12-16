using System.Collections;
using UnityEngine;

public class JumpState : BaseState
{
    public JumpState(FSMComponent ownerFSMCompoent) : base(ownerFSMCompoent)
    {
        stateName = "Jump";
    }
}
