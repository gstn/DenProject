using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Assets/Data/Inputs/Availability Layers/", menuName = "ConfigData/Inputs/New Availability Layer", order = 1)]
[System.Serializable]
public class InputAvailabilityLayer: ScriptableObject
{
    public string availabiltyLayerId;
    public List<InputAction> availableInputActions;
    public bool isInversed = false;


    public bool IsActionAvailable(InputActionType actionType)
    {
        bool bActionTypeFound = false;
        int inputActionIndex = 0;
        while(!bActionTypeFound && inputActionIndex < availableInputActions.Count )
        {
            bActionTypeFound = availableInputActions[inputActionIndex] != null && availableInputActions[inputActionIndex].actionType == actionType;
        }

        return isInversed ? !bActionTypeFound : bActionTypeFound;
    }
}
