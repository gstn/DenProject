using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CharacterControllerScript))]

public class ThirdPersonCameraEditor : Editor
{
    private Transform cameraLookAtTransform;
    private static GUIContent innerObjectPrompt = new GUIContent("Camera Config", "Provide an Inner Object asset to define the Outer Object's appearance");

    CharacterControllerScript characterController;
    CameraConfig cameraConfig;
    bool cameraConfigFoldout = false;
    ThirdPersonCameraComponent thirdPersonCameraComponent;
    SerializedProperty cameraConfigProperty;

    void OnEnable()
    {
        characterController = target as CharacterControllerScript;

        if (characterController != null)
        {
            cameraLookAtTransform = characterController.gameObject.transform;
        }
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        serializedObject.Update();

        //get planet config property
        cameraConfigProperty = serializedObject.FindProperty("cameraConfig");
        EditorGUILayout.PropertyField(cameraConfigProperty, innerObjectPrompt);

        if (cameraConfigFoldout = EditorGUILayout.Foldout(cameraConfigFoldout, innerObjectPrompt))
        {
            CameraConfig cameraConfiG = (CameraConfig)cameraConfigProperty.objectReferenceValue;
            //draw planet config editor
            Editor planetConfigEditor = Editor.CreateEditor(cameraConfiG);
            planetConfigEditor.DrawDefaultInspector();
        }

        /*
        //Get noise property
        noiseConfigProperty = planetConfigEditor.serializedObject.FindProperty("noiseConfig");
        NoiseConfig noiseObj = (NoiseConfig)noiseConfigProperty.objectReferenceValue;
        //Draw noise config editor
        Editor noiseConfigEditor = Editor.CreateEditor(noiseObj);
        noiseConfigEditor.DrawDefaultInspector();
        */
        serializedObject.ApplyModifiedProperties();
    }

        void OnSceneGUI()
    {
        characterController = target as CharacterControllerScript; 

        if (cameraLookAtTransform != null && characterController != null)
        {
            float heightOffset = 0.0f;
            //draw orbit around
            if (characterController.cameraConfig != null)
            {
                Handles.matrix = cameraLookAtTransform.localToWorldMatrix;
                for (int i = 0; i < characterController.cameraConfig.cameraOrbits.Length; i++)
                {
                    Handles.color = characterController.cameraConfig.cameraOrbits[i].debugColor;

                    heightOffset += characterController.cameraConfig.cameraOrbits[i].orbitHeightOffset;
                    Vector3 discCenter = new Vector3(.0f, heightOffset, .0f);
                    Handles.DrawWireDisc(discCenter, cameraLookAtTransform.up, characterController.cameraConfig.cameraOrbits[i].orbitRadius);
                }
            }
        }


    }
}
