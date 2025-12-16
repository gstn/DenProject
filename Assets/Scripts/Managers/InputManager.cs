using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class InputManager : MonoBehaviour
{
    private static InputManager _instance;
    public InputAvailabilityLayer currentAvailabilityLayer;
    public InputActionList characterInputActionList;
    public List<InputActionDataHandler> debug_inputActionsData = new List<InputActionDataHandler>();
    private Dictionary<InputAction, InputActionDataHandler> inputActionsDatas = new Dictionary<InputAction, InputActionDataHandler>();
    private Dictionary<InputActionType, InputAction> inputActionFromType = new Dictionary<InputActionType, InputAction>();
    private Stack<InputAction> inputStack = new Stack<InputAction>();
    public bool bShowDebug = false;
    private bool bIsInit = false;
    public static InputManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var goInstance = new GameObject("_InputManager");
                _instance = goInstance.AddComponent<InputManager>();
                _instance.characterInputActionList = Resources.Load<InputActionList>("PlayerInputActions");
                _instance.Init();
            }

            return _instance;
        }
        set { }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
    }

    // Use this for initialization
    public void Init()
    {
        //Debug.Log("Init Input Manager");
        if (false == bIsInit)
        {
            //init input list
            foreach (InputAction inputAction in characterInputActionList.inputActionList)
            {
                if (inputAction != null)
                {
                    //Debug.Log(inputAction.actionType + " added to input manager");
                    InputActionDataHandler dataHandler = new InputActionDataHandler(inputAction.actionType);
                    debug_inputActionsData.Add(dataHandler);
                    inputActionsDatas.Add(inputAction, dataHandler);
                    inputActionFromType.Add(inputAction.actionType, inputAction);
                }
                else
                {
                    Debug.LogWarning("Null input action inside InputManager");
                }
            }
            bIsInit = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateInputStack();
    }

    public void UpdateInputStack()
    {
        foreach (KeyValuePair<InputAction, InputActionDataHandler> inputActionDataPair in inputActionsDatas)
        {
            inputActionDataPair.Key.ComputeValue(inputActionDataPair.Value);
        }
    }

    public bool IsActionActive(InputActionType actionType)
    {
        if(currentAvailabilityLayer != null)
        {
            if(currentAvailabilityLayer.IsActionAvailable(actionType))
            {
                return false;
            }
        }
        if (inputActionFromType.ContainsKey(actionType))
        {
            InputAction inputAction = inputActionFromType[actionType];
            return inputActionsDatas[inputAction].IsActionActive;
        }
        else
        {
            Debug.LogWarning("No action type [" + actionType + "] found inside InputManager");
        }

        return false;
    }

    public Vector2 GetActionValueAsVector2(InputActionType actionType)
    {
        if(IsActionActive(actionType))
        {
            if (inputActionFromType.ContainsKey(actionType) && inputActionsDatas.ContainsKey(inputActionFromType[actionType]))
            {
                return inputActionsDatas[inputActionFromType[actionType]].Vector2Value;
            }
            else
            {
                if(false == inputActionFromType.ContainsKey(actionType))
                {
                    Debug.LogWarning("InputManager: No action found " + actionType);
                }
            }
        }
        return Vector2.zero;
    }

    public float GetActionValueAsFloat(InputActionType actionType)
    {
        if (IsActionActive(actionType))
        {
            return inputActionsDatas[inputActionFromType[actionType]].FloatValue;
        }
        return 0.0f;
    }

    private void OnGUI()
    {
        if(bShowDebug)
        { 
            int yDelta = 10; //Mathf.RoundToInt(Screen.safeArea.y);
            int xDelta = 10;// Mathf.RoundToInt(Screen.safeArea.x);
            foreach (KeyValuePair<InputAction, InputActionDataHandler> inputActionDataPair in inputActionsDatas)
            {
                inputActionDataPair.Key.DebugGUI(inputActionDataPair.Value, ref xDelta, ref yDelta, 10);
            }
        }
    }
}
