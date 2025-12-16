using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class JumpData
{
    public float jumpHeight;
    public float timeToJumpApex;
    public string jumpInputAnimatorKey = "jump";

}

[CreateAssetMenu(fileName = "Assets/Data/MoveConfig", menuName = "ConfigData/Move", order = 1)]
[System.Serializable]
public class MoveComponentConfig : ScriptableObject
{
    public float walkSpeed = 5.0f;
    public float runSpeed = 10.0f;
    public float moveSmoothDelay = 0.2f;
    public float rotationSmoothDelay = 0.1f;
    public string moveSpeedAnimatorKey = "moveSpeedRatio";
    public string moveInputXAnimatorKey = "moveX";
    public string moveInputYAnimatorKey = "moveY";

    public List<JumpData> jumpDatas;
}

