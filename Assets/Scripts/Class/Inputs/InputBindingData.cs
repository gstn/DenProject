using System.Collections;
using System.Collections.Generic;



public class InputBindingData {

	//Singleton Pattern
	private static InputBindingData _inputBindingData;
	public static InputBindingData BindingData{
		get{
			if (_inputBindingData == null) {
				_inputBindingData = new InputBindingData ();
			}

			return _inputBindingData;
		}
	}

	protected InputBindingData()
	{
		inputBindingList.Add ("Jump", "joystick button 0");
		inputBindingList.Add ("Attack", "joystick button 1");
		inputBindingList.Add ("Run", "joystick button 2");
	}

	private Dictionary<string, string> inputBindingList = new Dictionary<string, string> ();
	private List<string> actionKeyList;

	public void Bind(string action, string input)
	{
		inputBindingList[action] = input;
	}

	public string GetBind(string actionName){
		return inputBindingList [actionName];
	}

	public List<string> ActionKeys{

		get{
			if (actionKeyList == null) {
				actionKeyList = new List<string> (inputBindingList.Keys);
			}
			return actionKeyList;
		}
	}

}
