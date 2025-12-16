using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BindingInputControllerScript : MonoBehaviour {

	private InputBindingData _inputBindingData;

	public RectTransform inputBindingFieldContainer;
	public GameObject inputBindingField;
	private List<string> bindingActionList;
	private string actionToBind = string.Empty;

	void Awake()
	{
		_inputBindingData = InputBindingData.BindingData;
		bindingActionList = _inputBindingData.ActionKeys;
		//PlayerPrefs.DeleteAll ();
	}

	// Use this for initialization
	void Start () {
		
	

		//Load binding input stored in playerprefs
		LoadBindingInputs ();

		//foreach action (Jump, Run,...) create a new Binding Field linked to it
		foreach (string actionName in bindingActionList)
        {

			var bindingField = Instantiate (inputBindingField, Vector2.zero, Quaternion.identity, inputBindingFieldContainer);
			var script = bindingField.GetComponent<InputBindingFieldScript> ();

			//set up action name and his binding value
			script.actionName.text = actionName;
			script.actionBindinValue.text = _inputBindingData.GetBind(actionName);

			//set new binding event
			script.bindingActionButton.onClick.AddListener (() => {
				//_inputBindingData.Bind(actionName, "press a button");
				actionToBind = actionName;
                Debug.Log(actionName);
			});
		}

	}

	// Update is called once per frame
	void Update () {
        Debug.Log(InputUtils.GetGameControllerButtonDown());
		//Up
		if (!string.IsNullOrEmpty (actionToBind)) {
			string bind = InputUtils.GetGameControllerButtonDown ();
			if (!string.IsNullOrEmpty (bind)) {
                Debug.Log(actionToBind+"  "+bind );

                _inputBindingData.Bind (actionToBind, bind);
				actionToBind = string.Empty;
				bind = string.Empty;
			}
		}
	}

	public void SaveBindingInputs()
	{
		foreach (string actionName in bindingActionList) {
			PlayerPrefs.SetString (actionName, _inputBindingData.GetBind(actionName));
		}
		PlayerPrefs.Save ();
	}

	public void LoadBindingInputs()
	{
		foreach (string actionName in bindingActionList) {
			if (PlayerPrefs.HasKey (actionName)) {
				_inputBindingData.Bind (actionName, PlayerPrefs.GetString (actionName));
			}
		}
	}


}
