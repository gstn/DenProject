using UnityEngine;

[CreateAssetMenu(fileName = "Assets/Data/Inputs/Actions/Button", menuName = "ConfigData/Inputs/New Input Button", order = 1)]

[System.Serializable]

public class InputAction_Button : InputAction
{
    public InputState inputBehavior = InputState.Released;
    public string keyName;
    public float fPressedActivationDelay;
    public float fHoldTimeActivation;

    public InputAction_Button()
    {
        bIsStakable = true;
    }

    public override void ComputeValue( InputActionDataHandler dataHandler)
    {

        if (inputBehavior == InputState.Released)
        {
            dataHandler.IsActionActive = Input.GetKeyUp(keyName);
        }
        else if (inputBehavior == InputState.Pressed)
        {
            dataHandler.IsActionActive = Input.GetKeyDown(keyName);
        }
        else if (inputBehavior == InputState.Hold)
        {
            dataHandler.IsActionActive = Input.GetKey(keyName);
            if (dataHandler.IsActionActive)
            {
                if (fHoldTimeActivation > 0.0f)
                {
                    //key was hold before ?
                    if (dataHandler.StartHoldTime < 0.0f)
                    {
                        dataHandler.StartHoldTime = Time.time;
                    } 
                    else
                    {
                        //check for how long the key is hold
                        float fHoldTime = Time.time - dataHandler.StartHoldTime;
                        dataHandler.IsActionActive = fHoldTimeActivation < fHoldTime;

                    }
                }
            }
            else
            {
                dataHandler.StartHoldTime = -1.0f;
            }
        }
        else if (inputBehavior == InputState.Toggle)
        {
            if (Input.GetKeyUp(keyName))
            {
                dataHandler.IsActionActive = !dataHandler.IsActionActive;
            }
        }
    }

    public override void DebugGUI(InputActionDataHandler dataHandler, ref int _x, ref int _y, int _fontSize = 9)
    {
        Color bgColor = new Color(0.2f,0.2f,0.2f,0.7f);
        GUIStyle guiStyle = new GUIStyle();
        Texture2D bgTex = new Texture2D(1, 1);
        bgTex.SetPixel(0,0,bgColor);
        bgTex.Apply();
        guiStyle.normal.background = bgTex;
        guiStyle.normal.textColor = dataHandler.IsActionActive ? Color.green : Color.white;
        guiStyle.fontSize = _fontSize;
        guiStyle.fixedHeight = 0;
        string holdBehaviorDebug = "";
        if(inputBehavior == InputState.Hold)
        {
            if (dataHandler.StartHoldTime > 0.0f)
            {
                holdBehaviorDebug = "hold time: " + (Time.time - dataHandler.StartHoldTime) + "s";
            }
        }
        GUI.Label(new Rect(_x, _y, Screen.width - (2*_x), guiStyle.fontSize), "InputAction_Button ["+ actionType.ToString()+"] Key["+keyName+"] Behavior["+inputBehavior.ToString()+"] "+ holdBehaviorDebug, guiStyle);
        _y += Mathf.RoundToInt(guiStyle.fontSize);
    }

    public override bool IsActive()
    {
        return base.IsActive();
    }

}
