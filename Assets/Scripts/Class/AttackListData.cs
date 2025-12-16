using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AttackListEntry {

    public string key;
    public AttackData attack;

}

[CreateAssetMenu(fileName = "Assets/Data/Attacks/AttackList", menuName = "ConfigData/Attack/New AttackList", order = 1)]
[System.Serializable]
public class AttackListData : ScriptableObject
{
    public List<AttackListEntry> attackList;

    public List<AttackData> GetAttackList()
    {
        List<AttackData> listToReturn = new List<AttackData>();

        foreach(AttackListEntry entry in attackList)
        {
            listToReturn.Add(entry.attack);
        }

        return listToReturn;
    }
}