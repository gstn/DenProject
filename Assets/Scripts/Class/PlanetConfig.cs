using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Assets/Data/Procedural/planetConfig", menuName = "ConfigData/Procedural/New Planet Config", order = 1)]
public class PlanetConfig : ScriptableObject
{
    public float radius;
    public float heightMax = 50;
    public NoiseConfig[] noiseConfigs;

}
