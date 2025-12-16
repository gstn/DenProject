using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class BaseCharacterEvent :  UnityEvent<BaseCharacter> { }

//Manage Hit component
public class HitComponent : BaseComponent
{
    public BaseCharacterEvent OnHitDetectedEvent;

    public HitComponent(BaseCharacter owner) : base(owner)
    {
        OnHitDetectedEvent = new BaseCharacterEvent();
    }
}
