using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Assets/Data/Inputs/inputActionList", menuName = "ConfigData/Inputs/New Input Action List", order = 1)]
public class InputActionList: ScriptableObject
{

    public List<InputAction> inputActionList = new List<InputAction>();

}
