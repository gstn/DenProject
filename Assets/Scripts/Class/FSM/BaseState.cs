using System.Collections;
using UnityEngine;


public abstract class BaseState
{
    public string stateName;
    public StateType stateType = StateType.None;

    protected FSMComponent ownerStateComponent;
    public BaseState(FSMComponent ownerFSMCompoent) { }
    public virtual void OnPushed()
    {

    }

    public virtual void OnPoped()
    {

    }
}

