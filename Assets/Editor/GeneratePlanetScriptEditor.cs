using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(GeneratePlanetScript), true)]
public class GeneratePlanetScriptEditor : Editor
{
    GeneratePlanetScript planetScript;

    SerializedProperty planetConfigProperty;
    SerializedProperty noiseConfigProperty;

    private static GUIContent innerObjectPrompt = new GUIContent("Inner Object", "Provide an Inner Object asset to define the Outer Object's appearance");

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        serializedObject.Update();

        //get planet config property
        planetConfigProperty = serializedObject.FindProperty("planetConfig");
        EditorGUILayout.PropertyField(planetConfigProperty, innerObjectPrompt);
        PlanetConfig planetObj = (PlanetConfig)planetConfigProperty.objectReferenceValue;
        //draw planet config editor
        Editor planetConfigEditor = Editor.CreateEditor(planetObj);
        planetConfigEditor.DrawDefaultInspector();

        /*
        //Get noise property
        noiseConfigProperty = planetConfigEditor.serializedObject.FindProperty("noiseConfig");
        NoiseConfig noiseObj = (NoiseConfig)noiseConfigProperty.objectReferenceValue;
        //Draw noise config editor
        Editor noiseConfigEditor = Editor.CreateEditor(noiseObj);
        noiseConfigEditor.DrawDefaultInspector();
        */
        serializedObject.ApplyModifiedProperties();

        //udpate if change are detected
        if ( GUI.changed)
        {
            planetScript.GeneratePlanet();
        }
    }

    private void OnEnable()
    {
        planetScript = (GeneratePlanetScript)target;
    }

}
