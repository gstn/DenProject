using System.Collections;
using UnityEngine;

[System.Serializable]
public class InputActionDataHandler
{
    // Use this for initialization

    [SerializeField] private InputActionType inputAction;
    [SerializeField] private float fFloatValue;
    [SerializeField] private Vector2 vector2Value;
    [SerializeField] private bool bIsActionActive;
    [SerializeField] private float fPressedTime = 0.0f;

    public InputActionDataHandler() { }

    public InputActionDataHandler(InputActionType p_inputActionType)
    {
        inputAction = p_inputActionType;
    }

    public float FloatValue { get => fFloatValue; set => fFloatValue = value; }
    public Vector2 Vector2Value { get => vector2Value; set => vector2Value = value; }
    public bool IsActionActive { get => bIsActionActive; set => bIsActionActive = value; }
    public float StartHoldTime { get => fPressedTime; set => fPressedTime = value; }

    public void ConsumeData()
    {
        fFloatValue = 0.0f;
        vector2Value = Vector2.zero;
        bIsActionActive = false;
        StartHoldTime = -0.0f;
    }
}
