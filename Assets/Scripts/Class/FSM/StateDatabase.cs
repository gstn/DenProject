using UnityEngine;
using System.Collections.Generic;

public enum StateType : int
{ 
    AttackState,
    GuardState,
    MoveState,
    HittedState,
    JumpState,
    FallingState,
    Count,
    None
}

[System.Serializable]
public class StateAvailibilityLayer
{
    public StateType stateType;
    public InputAvailabilityLayer availabilitylayer;
}

[CreateAssetMenu(fileName = "Assets/Data/Config/StateDB", menuName = "ConfigData/Inputs/State AL Config", order = 1)]

public class StateDatabase : ScriptableObject
{
    [SerializeField]
    private List<StateAvailibilityLayer> availabilityLayerList = new List<StateAvailibilityLayer>();

    public Dictionary<StateType, InputAvailabilityLayer> stateAvailabilityLayers = new Dictionary<StateType, InputAvailabilityLayer>();
    public void OnValidate()
    {
        if(stateAvailabilityLayers != null && availabilityLayerList != null)
        { 
            stateAvailabilityLayers.Clear();
            for(int i = 0; i < availabilityLayerList.Count; i++)
            {
                //check that we don't already have an AL for this state
                if (false == stateAvailabilityLayers.ContainsKey(availabilityLayerList[i].stateType))
                {
                    stateAvailabilityLayers.Add(availabilityLayerList[i].stateType, availabilityLayerList[i].availabilitylayer);
                }
                else
                {
                    Debug.LogWarning("State[" + availabilityLayerList[i].stateType.ToString() + "] already has an AL assign -> [" + stateAvailabilityLayers[availabilityLayerList[i].stateType] + "]");
                }
            }
        }
    }
}

