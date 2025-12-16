using System.Collections;
using UnityEngine;


public class FSMComponent : BaseComponent
{


    public FSMComponent(BaseCharacter owner) : base(owner)
    {
    }


    public void PushState(BaseState newState)
    {
        //InputManager.Instance.currentAvailabilityLayer = newState.a
    }

    public string PopState()
    {
        return "";
    }

    public override void OnComponentUpdate(float deltaTime)
    {
       
    }
}


