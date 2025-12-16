using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Assets/Data/CameraConfig", menuName = "ConfigData/Camera", order = 1)]

public class CameraConfig : ScriptableObject
{

    public float maxTargetingDist = 100.0f;
    public const int K_CAMERA_ORBIT_NUMBER = 3;

    public float fRotationSensibilityX = 10;
    public float fRotationSensibilityY = 10;
    public float fDistanceFromTarget = 5f;
    public float fHeightFromTarget = 5.0f;
    public float fRotationSmoothDelay = 0.1f;
    public float fFollowSmoothDelay = 0.1f;

    public float fPitchMaxAngle = 80f;
    public float fPitchMinAngle = -15f;
    public Vector3 fCameraLockOffset = new Vector3(40.0f, -10.0f);

    public bool activeDebug = false;

    public CameraOrbit[] cameraOrbits;
}

[System.Serializable]
public class CameraOrbit
{
    public float orbitHeightOffset;
    public float orbitRadius;
    public Color debugColor;
}