using UnityEngine;

[System.Serializable]

[CreateAssetMenu(fileName = "Assets/Data/Inputs/Actions/Vector2D", menuName = "ConfigData/Inputs/New Input Vector2D", order = 1)]

public class InputAction_Vector2D : InputAction
{
    public InputAction_Axis axisX;
    public InputAction_Axis axisY;
    private InputActionDataHandler axisXData = new InputActionDataHandler();
    private InputActionDataHandler axisYData = new InputActionDataHandler();

    public override void ComputeValue(InputActionDataHandler dataHandler)
    {
        axisX.ComputeValue(axisXData);
        axisY.ComputeValue(axisYData);

        dataHandler.Vector2Value = new Vector2(axisXData.FloatValue, axisYData.FloatValue);
        dataHandler.Vector2Value.Normalize();
        dataHandler.IsActionActive = dataHandler.Vector2Value.magnitude > 0.0f;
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

        GUI.Label(new Rect(_x, _y, Screen.width - (2 * _x), guiStyle.fontSize), "InputAction_Axis[" + actionType.ToString() + "] Axis[" + axisX.unityAxisName + " ("+ axisX.positiveInputName+ ";"+ axisX.negativeInputName+ ")][" + axisY.unityAxisName + " (" + axisY.positiveInputName + ";" + axisY.negativeInputName + ")] Value[" + dataHandler.Vector2Value.ToString() + "]", guiStyle);
        _y += Mathf.RoundToInt(guiStyle.fontSize);
    }


    public override bool IsActive()
    {
        return base.IsActive();
    }
}
