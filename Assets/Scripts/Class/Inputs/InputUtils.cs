using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;


public class InputUtils  {

	public enum XboxInput : int {A=0, B=1, X=2, Y=3, LB=4, RB=5, BACK=6, START=7, LS=8, RS=9};

	public static string GetGameControllerButtonDown()
	{
		bool isKeyDown;
		int gameControllerIndex = 1;
		int buttonIndex = -1;
		string gameControllerButtonStringFormat = "joystick {0} button {1}";
		string gameControllerButtonString = string.Empty;;
		do
		{	
			buttonIndex++;
			gameControllerButtonString = string.Format(gameControllerButtonStringFormat, gameControllerIndex, buttonIndex);
			isKeyDown = Input.GetKeyDown(gameControllerButtonString);

		}while(!isKeyDown && buttonIndex < 11);


		return (isKeyDown)?gameControllerButtonString:string.Empty;;
	}

	public static string GetGameControllerButtonName<T>(string unityButtonName) where T : struct, IConvertible
	{
		Debug.Log (unityButtonName.Substring (unityButtonName.Length - 1));
		string inputButtonIndex = unityButtonName.Substring (unityButtonName.Length - 1);
		//return ((T)inputButtonIndex).ToString ();
		return ((T)Enum.Parse(typeof(T),unityButtonName.Substring (unityButtonName.Length - 1))).ToString();
	}
}
