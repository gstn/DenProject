using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//input controller in game 
public class InputController : MonoBehaviour {

	private InputBindingData IBD; 
	private List<string> bindingActionList;

	void Awake () {
		IBD = InputBindingData.BindingData;
		bindingActionList = new List<string> (IBD.ActionKeys);
	}

	// Use this for initialization
	void Start () {

		foreach (string joystickName in Input.GetJoystickNames()) {
			Debug.Log (joystickName);
		}

		foreach (string actionName in bindingActionList) {
			if (PlayerPrefs.HasKey (actionName)) {
				IBD.Bind (actionName, PlayerPrefs.GetString(actionName));
			}
		}

		foreach (string actionName in bindingActionList) {
			Debug.Log (actionName + " " + IBD.GetBind(actionName));
		}
	}

	// Update is called once per frame
	void Update () {

	}






}
