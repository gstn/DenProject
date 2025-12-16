using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InputBindingFieldScript : MonoBehaviour {

	private InputBindingData IBD; 

	public Text actionName;
	public Text actionBindinValue;
	public Button bindingActionButton;

	void Awake () {
		IBD = InputBindingData.BindingData;
	}
	// Use this for initialization
	void Start () {

	}
	
	// Update is called once per frame
	void Update () {
		//Update bind value only if needed
		if (actionBindinValue.text != IBD.GetBind(actionName.text)) {
			actionBindinValue.text = InputUtils.GetGameControllerButtonName<InputUtils.XboxInput>(IBD.GetBind(actionName.text));
		}

	}
}
