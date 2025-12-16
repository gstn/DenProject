using System.Collections;
using UnityEngine;

public class HittedState : BaseState
{
    public HittedState(FSMComponent ownerFSMCompoent) : base(ownerFSMCompoent)
    {
        stateName = "Hitted";
    }
}
