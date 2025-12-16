using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Assets/Data/Attacks/attack", menuName = "ConfigData/Attack/New Attack", order = 1)]
public class AttackData : ScriptableObject
{
    public int damages = 1;
    public AnimationClip attackAnimation;
    [ReadOnly] public float animationFrameDuration;
    public string boneAnchorName = "";
    public Vector3 hitBoxSize = Vector3.one;
    public Vector3 attackDirection = Vector3.forward;
    public float range = 2.0f;
    public int hitNumber = 1;

    public int attackFrameDuration = 15;
    public int buildUpFrame = 5;
    public int strikeWindow = 3;
    public int releaseFrame = 2;

    public void OnValidate()
    {
        if (attackAnimation != null)
        {
            animationFrameDuration = attackAnimation.length * attackAnimation.frameRate;
        }
        else
        {
            animationFrameDuration = -1;
        }
    }

    public override string ToString()
    {
        return "[range #" + range + "#] "+
            "[hitNumber #" + hitNumber + "#] " +
            "[buildup #" + buildUpFrame + "#] "+
            "[strikeWindow #" + strikeWindow + "#] "+
            "[releaseFrame #" + releaseFrame + "#]";
    }
}


