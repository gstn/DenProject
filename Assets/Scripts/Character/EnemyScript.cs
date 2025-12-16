using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemyScript : BaseCharacter
{

    public List<AttackEntry> tmp;

    public AttackData equippedAttack;
    public AttackData bestAttackToEquip;

    private EnemyConfig enemyConfig;

    private Vector3 _moveDirection = Vector3.zero;
    private Vector3 _lookAtDirection;
    private bool _hasAttackTicket = false;
    private float _rotationVelocity;

    public ScreenFacingFillingBarScript healthBar;

    public BaseCharacter targetPlayer = null;

    public UnityEvent EnemyConfigChangedEvent;
    public EnemyScript() : base()
    {
    }

    public Vector3 MoveDirection
    {
        get { return _moveDirection; }
        set { _moveDirection = value; }
    }

    public Vector3 LookAtDirection
    {
        get
        {
            return _lookAtDirection;
        }

        set
        {
            _lookAtDirection = value;
        }
    }

    public EnemyConfig EnemyConfig 
    { 
        get => enemyConfig;
        set
        {
            enemyConfig = value;
            moveConfig = enemyConfig.moveConfig;
            EnemyConfigChangedEvent.Invoke();
        }
    }

    public override void Awake()
    {
        EnemyConfigChangedEvent.AddListener(OnEnemyConfigChange);
    }

    private void Start()
    {
        
    }

    private void OnEnemyConfigChange()
    {
        Init();
    }
	
    public override void Init()
    {
        base.Init();
        AIManager.Instance.RegisterAI(this);
        if (healthComponent != null)
        {
            healthComponent.Init(EnemyConfig.health);
        }

        if (EnemyConfig != null)
        {
            attackComponent.Init(EnemyConfig.attackList);
        }
    }

	// Update is called once per frame
	void FixedUpdate () {

        if (EnemyConfig != null && EnemyConfig.canMove)
        {
            moveComponent.MoveDirection = MoveDirection;
            moveComponent.FacingDirection = LookAtDirection;
            moveComponent.Move();
        }
    }

    public override void OnUpdate(float fDeltaTime)
    {

        //DEBUG
        tmp = attackComponent.availableAttacks;
        equippedAttack = attackComponent.equippedAttack;
        bestAttackToEquip = attackComponent.bestAttackToEquip;
        //

        _hasAttackTicket = AIManager.Instance.RequestAttackTicket(this);

        if (CanPerfomAttack())
        {
            attackComponent.LaunchAttack();
        }
    }
    public override void OnHealthChanged(int currentHealth, int prevHealth)
    {
        base.OnHealthChanged(currentHealth, prevHealth);
        if (healthBar != null)
        {
            healthBar.SetBarFillingRatio(healthComponent.GetResourcesAmountRatio());
        }
    }

    public override void OnDeathDetected()
    {
        AIManager.Instance.UnregisterAI(this);

        base.OnDeathDetected();
    }

    public override AttackData GetBestAttack()
    {
        AttackData bestAttack = null;
        float bestDist = System.Single.MaxValue;
        float bestCooldown = System.Single.MaxValue;
        //try to find attack with the best range according to target position
        foreach (AttackEntry attackEntry in attackComponent.availableAttacks)
        {
            if (Mathf.Approximately(attackEntry.currentCooldown, 0.0f))
            {
                bestCooldown = 0.0f;

                //attach hit position is better than previous one ?
                if (GetDistBetweenAttackHitAndTarget(attackEntry.attack, targetPlayer) < bestDist)
                {
                    //new best attack
                    bestDist = GetDistBetweenAttackHitAndTarget(attackEntry.attack, targetPlayer);
                    bestAttack = attackEntry.attack;

                }
            }else
            {
                //attack in cooldown ?
                if (attackEntry.currentCooldown < bestCooldown)
                {
                    bestCooldown = attackEntry.currentCooldown;
                    bestAttack = attackEntry.attack;
                }
            }
        }

        return bestAttack;
    }

    public float GetDistBetweenAttackHitAndTarget(AttackData attack, BaseCharacter target)
    {

        if (target != null && attack != null)
        {
            Vector3 HitPosition = this.transform.position + this.transform.rotation * attack.attackDirection * attack.range;

            return Vector3.Distance(HitPosition, target.transform.position);
        }

        return System.Single.MaxValue;
    }


    private bool CanPerfomAttack()
    {
        return attackComponent.GetAttackPhase() == AttackPhase.NotAttacking
            && attackComponent.GetTarget() != null
            && attackComponent.CanAttack()
            && EnemyConfig.attackSucceedProba >= Random.Range(1, 100)
            && EnemyConfig.attackSucceedProba != 0
            && _hasAttackTicket;
    }

    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        if (EnemyConfig != null && moveComponent != null)
        {
            Gizmos.color = Color.red;
            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.DrawLine(transform.position, transform.position + LookAtDirection * 5.0f);

            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * 4.0f);
            //Gizmos.color = Color.red;
            //Gizmos.DrawLine(transform.position, transform.position + transform.forward * EnemyConfig.distFromTarget.min);

            //Gizmos.color = Color.green;
            //Gizmos.DrawLine(transform.position, transform.position + transform.right * EnemyConfig.distFromOtherEnemy.max);
            //Gizmos.color = Color.red;
            //Gizmos.DrawLine(transform.position, transform.position + transform.right * EnemyConfig.distFromOtherEnemy.min);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, transform.position + _moveDirection * 3.0f);

            Gizmos.color = EnemyConfig.debugColor;
            if (_hasAttackTicket)
            {
                Gizmos.color = Color.green;
            }
            else
            {
                Gizmos.color = Color.red;
            }
            Gizmos.DrawSphere(this.transform.position + this.transform.up * 2.0f, 0.25f);

        }
    }

}
