using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum InputState { Pressed, Released, Hold, Toggle}
public enum InputActionType : int
{
    AttackLight = 0,
    AttackLightAlt,
    AttackHeavy,
    AttackHeavyAlt,
    Move,
    Camera,
    Lock,
    SwitchTarget,
    Guard,
    Menu,
    Jump,
    DrawBow,
    Fire,
    Dodge,
    Rush,
    NONE
}


public abstract class InputAction : ScriptableObject
{
    public InputActionType actionType;
    public bool bIsStakable = false;
    public virtual bool IsActive()
    {
        return false;
    }

    public abstract void ComputeValue(InputActionDataHandler dataHandler);
    public abstract void DebugGUI(InputActionDataHandler dataHandler, ref int _x, ref int _y, int _fontSize = 9);

}
