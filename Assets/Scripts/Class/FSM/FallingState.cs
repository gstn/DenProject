using System.Collections;
using UnityEngine;

public class FallingState : BaseState
{
    public FallingState(FSMComponent ownerFSMCompoent) : base(ownerFSMCompoent)
    {
        stateName = "Falling";
    }
}
