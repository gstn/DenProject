using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct MinMaxPair
{
    public float min;
    public float max;
};

[System.Serializable]
public class AttackEntry
{
    public AttackData attack;
    public MinMaxPair cooldown;
    public float currentCooldown;


    public AttackEntry(AttackData attackData)
    {
        attack = attackData;
        currentCooldown = 0.0f;
        cooldown = new MinMaxPair();
    }

    public AttackEntry(AttackData attackData, MinMaxPair cd)
    {
        attack = attackData;
        currentCooldown = 0.0f;
        cooldown = cd;
    }

    public override bool Equals(object obj)
    {
        if (!(obj is AttackEntry))
        {
            return false;
        }

        var status = (AttackEntry)obj;
        return EqualityComparer<AttackData>.Default.Equals(attack, status.attack);
    }

    public override int GetHashCode()
    {
        return 1483186565 + EqualityComparer<AttackData>.Default.GetHashCode(attack);
    }
}

[System.Serializable]
public struct AttackEntryData
{
    public AttackData attack;
    public MinMaxPair cooldown;

    public override bool Equals(object obj)
    {
        if (!(obj is AttackEntryData))
        {
            return false;
        }

        var entry = (AttackEntryData)obj;
        return EqualityComparer<AttackData>.Default.Equals(attack, entry.attack);
    }

    public override int GetHashCode()
    {
        return 1483186565 + EqualityComparer<AttackData>.Default.GetHashCode(attack);
    }

    public static bool operator ==(AttackEntryData x, AttackEntryData y)
    {
        return x.attack == y.attack;
    }
    public static bool operator !=(AttackEntryData x, AttackEntryData y)
    {
        return !(x == y);
    }
};

[CreateAssetMenu(fileName = "Data/Enemies/", menuName = "ConfigData/Enemy", order = 1)]
public class EnemyConfig : ScriptableObject {
    public EnemyScript spawnedPrefab = null;
    public MoveComponentConfig moveConfig = null;
    public float moveSpeed = 5.0f;
    public int health = 3;
    public bool canAttack = true;
    public List<AttackEntryData> attackList = new List<AttackEntryData>();
    [Range(0,100)]
    public int attackSucceedProba = 50;
    public MinMaxPair distFromOtherEnemy;
    public MinMaxPair distFromTarget;
    public bool canMove = true;
    public Color debugColor;
}
