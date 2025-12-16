using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIManager : MonoBehaviour {

    private static AIManager _instance;

    public List<EnemyScript> AIs = new List<EnemyScript>();
    public Transform playerTransform; //player

    public struct TargetData
    {
        public EnemyScript enemyScript;
        public float distFromPlayer;
        public float angleFromForward;
        public Transform transform;
    }

    public static AIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var aiManagerObject = new GameObject("_AIManager");
                _instance = aiManagerObject.AddComponent<AIManager>();
            }

            return _instance;
        }
    }

    // Use this for initialization
    void Start () {

    }

    public void RegisterAI(EnemyScript _newEnemy)
    {

        if (WorldManager.Instance.playerGO != null)
        {
            playerTransform = WorldManager.Instance.playerGO.transform;
        }

        if (playerTransform == null)
            return;
        //ensure that we do not have already added this AI
        AIs.Remove(_newEnemy);
        AIs.Add(_newEnemy);
        _newEnemy.targetPlayer = playerTransform.GetComponent<BaseCharacter>();
        
    }

    public void UnregisterAI(EnemyScript _newEnemy)
    {
        AIs.Remove(_newEnemy);
    }

    // Update is called once per frame
    void FixedUpdate () {

        UpdateAIsMovingDirection();
    }

    public List<TargetData> GetEnemiesInRange(Vector3 _forward, Transform _from, float _toDist)
    {
        List<TargetData> inRangeEnemies = new List<TargetData>();
        TargetData currentPotentialTarget = new TargetData();

        foreach (EnemyScript enemy in AIs)
        {
            Vector3 dirFromToEnemy = enemy.gameObject.transform.position - _from.position;
            float distanceFromPlayer = dirFromToEnemy.magnitude;
            if (distanceFromPlayer < _toDist)
            {
                currentPotentialTarget.enemyScript = enemy;
                currentPotentialTarget.distFromPlayer = distanceFromPlayer;
                currentPotentialTarget.angleFromForward = Vector3.SignedAngle(_forward, dirFromToEnemy, _from.up);
                inRangeEnemies.Add(currentPotentialTarget);
            }
        }
        return inRangeEnemies;
    }


    private void UpdateAIsMovingDirection()
    {
        //more than one AI, so we should manage position for those who cannot attack
        for (int aiIndex = 0; aiIndex < AIs.Count; aiIndex++)
        {
            EnemyScript enemy = AIs[aiIndex];
            if (enemy != null && playerTransform != null )
            {
                Vector3 movingDir = Vector3.zero;
                if (enemy.GetAttackComponent().GetAttackPhase() == AttackPhase.NotAttacking)
                {
                    MovingRule_DistanceFromTarget(ref movingDir, enemy, playerTransform);
                    MovingRule_DistanceFromOtherAI(ref movingDir, enemy);

                    movingDir.y = 0.0f;
                    enemy.MoveDirection = movingDir.normalized;

                    enemy.LookAtDirection = (playerTransform.position - enemy.transform.position).normalized;
                }
            }
        }
    }

    public bool RequestAttackTicket(EnemyScript enemy)
    {
        return AIs.Count == 1 || AIs.Count > 0 && AIs[0] == enemy;
    }

    void MovingRule_DistanceFromOtherAI(ref Vector3 MovingDirection, EnemyScript enemy)
    {
        foreach (EnemyScript otherEnemy in AIs)
        {
            if (otherEnemy != enemy && otherEnemy != null)
            {
                float distFromOther = Vector3.Distance(otherEnemy.transform.position, enemy.transform.position);
                if (distFromOther > enemy.EnemyConfig.distFromOtherEnemy.max && enemy.EnemyConfig.distFromOtherEnemy.max > 0.0f)
                {
                    MovingDirection += (otherEnemy.transform.position - enemy.transform.position).normalized;
                }
                else if (distFromOther < enemy.EnemyConfig.distFromOtherEnemy.min && enemy.EnemyConfig.distFromOtherEnemy.min > 0.0f)
                {
                    MovingDirection -= (otherEnemy.transform.position - enemy.transform.position).normalized;
                }
            }
        }
    }

    void MovingRule_DistanceFromTarget(ref Vector3 movingDirection, EnemyScript enemy, Transform target)
    {
        if (target != null && enemy != null)
        {
            float currentDistFromTarget = Vector3.Distance(target.position, enemy.transform.position);
            if (AIs[0] == enemy)
            {
                float minDistFromTarget = 3.0f;
                float maxDistFromtarget = 4.0f;

                if (enemy.GetAttackComponent().bestAttackToEquip != null)
                {
                    float attackRange = enemy.GetAttackComponent().bestAttackToEquip.range;
                    float attackRangeBuffer = enemy.GetAttackComponent().bestAttackToEquip.hitBoxSize.magnitude;
                    maxDistFromtarget = attackRange + attackRangeBuffer / 2.0f;
                    minDistFromTarget = attackRange - attackRangeBuffer / 2.0f;
                }

                Vector3 tmpMoveDirection = Vector3.zero;
                //first AI in ranking, so go close to target

                //to far from target should get closer
                if (currentDistFromTarget > maxDistFromtarget)
                {
                    tmpMoveDirection = (target.position - enemy.transform.position).normalized;
                }
                else if (currentDistFromTarget < minDistFromTarget)
                {
                    tmpMoveDirection = (enemy.transform.position - target.position).normalized;
                }

                movingDirection += tmpMoveDirection;
            }
            else
            {
                //keep dist from target between min max define in EnemyConfig 
                if (currentDistFromTarget > enemy.EnemyConfig.distFromTarget.max)
                {
                    movingDirection += (target.position - enemy.transform.position).normalized;
                }
                else if (currentDistFromTarget < enemy.EnemyConfig.distFromTarget.min)
                {
                    movingDirection -= (target.position - enemy.transform.position).normalized;
                }
            }
        }
    }
}
