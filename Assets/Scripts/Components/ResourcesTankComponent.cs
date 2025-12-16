using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class IntValueChangedEvent : UnityEvent<int,int> { }

public class ResourcesTankComponent : BaseComponent
{
    public IntValueChangedEvent OnAmountChangedEvent;
    protected int _tankMaxCapacity;
    protected int _iCurrentResourcesAmount;

    public ResourcesTankComponent(BaseCharacter owner) : base(owner)
    {
        OnAmountChangedEvent = new IntValueChangedEvent();
    }


    public ResourcesTankComponent(BaseCharacter owner, int durabilityMax) : base(owner)
    {
        Init(durabilityMax);
        OnAmountChangedEvent = new IntValueChangedEvent();
    }

    public int CurrentDurability
    {
        get
        {
            return _iCurrentResourcesAmount;
        }

        private set
        {
            _iCurrentResourcesAmount = value;
        }
    }

    public void Init(int initialDurability)
    {
        _tankMaxCapacity = initialDurability;
        _iCurrentResourcesAmount = initialDurability;
    }

    public void ChangeResourcesAmount(int amount)
    {
        _iCurrentResourcesAmount += amount;
        //_iCurrentResourcesAmount = Mathf.Clamp(_iCurrentResourcesAmount, 0, _tankMaxCapacity);
        OnAmountChangedEvent.Invoke(_iCurrentResourcesAmount, _iCurrentResourcesAmount - amount);
    }

    public float GetResourcesAmountRatio()
    {
        return (float)_iCurrentResourcesAmount / (float)_tankMaxCapacity;
    }


}
