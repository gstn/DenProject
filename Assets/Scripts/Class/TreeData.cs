using System.Collections;
using System.Collections.Generic;
using UnityEngine;




[CreateAssetMenu(fileName = "Assets/Data/LD/TreeData", menuName = "ConfigData/LD/New Tree Data", order = 1)]
public class TreeData : ScriptableObject
{
    [System.Serializable]
    public class TreeLevelData
    {
        public int iRequieredXP;
        public float fSafeAreaRadius;

    }
    public List<TreeLevelData> LevelsData = new List<TreeLevelData>();
}
