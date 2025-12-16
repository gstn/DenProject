using UnityEngine;

[CreateAssetMenu(fileName = "Assets/Data/Inputs/Actions/Axis", menuName = "ConfigData/Inputs/New Input Axis", order = 1)]

[System.Serializable]

public class InputAction_Axis : InputAction
{
    public string unityAxisName;
    public float fDeadZone;
    public string positiveInputName;
    public string negativeInputName;


    public override void ComputeValue( InputActionDataHandler dataHandler)
    {
        float fValue = 0.0f;
        float fUnityAxisValue = Input.GetAxisRaw(unityAxisName);
        fValue = 0.0f;

        if (Mathf.Abs(fUnityAxisValue) > 0.0f)
        {
            fValue = fUnityAxisValue;
        }
        else
        {
            if(positiveInputName != string.Empty && Input.GetKeyDown(positiveInputName))
            {
                fValue += 1.0f;
            }

            if (negativeInputName != string.Empty && Input.GetKeyDown(negativeInputName))
            {
                fValue -= 1.0f;
            }
        }

        if(Mathf.Abs(fValue) <= fDeadZone)
        {
            fValue = 0.0f;
        }
        dataHandler.FloatValue = fValue;
        dataHandler.IsActionActive = Mathf.Abs(fValue) > 0.0f;
    }

    public override bool IsActive()
    {
        return base.IsActive();
    }

    public override void DebugGUI(InputActionDataHandler dataHandler, ref int _x, ref int _y, int _fontSize = 9)
    {
        Color bgColor = new Color(0.2f, 0.2f, 0.2f, 0.7f);
        GUIStyle guiStyle = new GUIStyle();
        Texture2D bgTex = new Texture2D(1, 1);
        bgTex.SetPixel(0, 0, bgColor);
        bgTex.Apply();
        guiStyle.normal.background = bgTex;
        guiStyle.normal.textColor = dataHandler.IsActionActive ? Color.green : Color.white;
        guiStyle.fontSize = _fontSize;

        GUI.Label(new Rect(_x, _y, Screen.width - (2 * _x), guiStyle.fontSize), "InputAction_Axis[" + actionType.ToString() + "] Key[" + unityAxisName + " ( " + positiveInputName + ";" + negativeInputName + ")] Value[" + dataHandler.FloatValue+"]", guiStyle) ;
        _y += Mathf.RoundToInt(guiStyle.fontSize);
    }


}
