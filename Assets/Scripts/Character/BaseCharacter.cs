using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BaseCharacter : MonoBehaviour, IDamageable<int>, ITargetable
{
    public MoveComponentConfig moveConfig;

    private List<BaseComponent> componentsToUpdate = new List<BaseComponent>();

    //Components
    protected HealthComponent healthComponent;
    protected AttackComponent attackComponent;
    protected MoveComponent moveComponent;
    protected HitComponent hitComponent;
    protected FSMComponent fsmComponent;

    protected Animator animator;
    protected AnimatorOverrideController animatorOverrideController;

    protected bool wantToRun = false;


    public HealthComponent GetHealthComponent()
    {
        return healthComponent;
    }

    public AttackComponent GetAttackComponent()
    {
        return attackComponent;
    }

    public MoveComponent GetMoveComponent()
    {
        return moveComponent;
    }

    public HitComponent GetHitComponent()
    {
        return hitComponent;
    }

    public FSMComponent GetFSMComponent()
    {
        return fsmComponent;
    }


    public BaseCharacter()
    {
        healthComponent = new HealthComponent(this);
        attackComponent = new AttackComponent(this);
        moveComponent = new MoveComponent(this);
        hitComponent = new HitComponent(this);
        fsmComponent = new FSMComponent(this);
    }

    public void TakeDamages(int amount)
    {
        int prevHealth = healthComponent.CurrentDurability;
        healthComponent.ChangeResourcesAmount(-amount);
        healthComponent.OnAmountChangedEvent.Invoke(healthComponent.CurrentDurability, prevHealth);
    }

    public virtual void Awake()
    {
        Init();
    }

    //
    // Summary:
    //    call by MonoBehavior Awake() Function
    //
    public virtual void Init()
    {
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            //for (int i = 0; i < animator.runtimeAnimatorController.animationClips.Length; i++)
            //    Debug.Log(""+animator.runtimeAnimatorController.animationClips[i].name);

            animatorOverrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
        }
        //Set layer has attackable to perform hit detection on attack
        gameObject.layer = LayerMask.NameToLayer("Attackable");
        //Init Component
        moveComponent.Init(moveConfig);

        if (healthComponent != null)
        {
            healthComponent.OnAmountChangedEvent.AddListener(OnHealthChanged);
        }

        if (hitComponent != null)
        {
            hitComponent.OnHitDetectedEvent.AddListener(OnHitDetected);
        }
    }

    public void ManageIncomingAttack(AttackData incomingAttack)
    {
        TakeDamages(incomingAttack.damages);
    }

    public virtual void OnHealthChanged(int currentValue, int prevValue)
    {

        float healthRatio = healthComponent.GetResourcesAmountRatio();

        if (Mathf.Approximately(healthRatio, 0.0f))
        {
            OnDeathDetected();
        }
    }

    public virtual void OnDeathDetected()
    {
        GameObject.Destroy(this.gameObject);
    }

    public virtual void OnHitDetected(BaseCharacter instigator)
    {
        ManageIncomingAttack(instigator.attackComponent.equippedAttack);
    }

    public virtual void Attack()
    {
    }

    public void RegisterComponentUpdate(BaseComponent component)
    {
        if(component.GetOwner() == this)
        {
            componentsToUpdate.Add(component);
        }
    }
    public void UnregisterComponentUpdate(BaseComponent component)
    {
        if (component.GetOwner() == this)
        {
            componentsToUpdate.Remove(component);
        }
    }

    void Update()
    {
        float fDeltaTime = Time.deltaTime;

        OnUpdate(fDeltaTime);
    }

    public virtual void OnUpdate(float fDeltaTime)
    {
        foreach (BaseComponent component in componentsToUpdate)
        {
            component.OnComponentUpdate(fDeltaTime);
        }
    }


    public virtual AttackData GetBestAttack()
    {
       return attackComponent.equippedAttack;
    }

    public virtual void OnDrawGizmos()
    {
        if (attackComponent != null)
        {
            if (attackComponent.equippedAttack != null)
            {
                switch(attackComponent.GetAttackPhase())
                {
                    case AttackPhase.NotAttacking:
                        Gizmos.color = Color.green;
                        break;

                    case AttackPhase.BuildUp:
                        Gizmos.color = Color.yellow;
                        break;

                    case AttackPhase.Strike:
                        Gizmos.color = Color.red;
                        break;

                    case AttackPhase.Release:
                        Gizmos.color = Color.blue;
                        break;

                }


                Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.localScale);
                Color col = Gizmos.color;
                if (!attackComponent.IsAttackAvailable(attackComponent.equippedAttack))
                {
                    col.a = 0.5f;
                }
                Gizmos.DrawCube(attackComponent.equippedAttack.attackDirection * attackComponent.equippedAttack.range, attackComponent.equippedAttack.hitBoxSize * 2.0f);

                if (attackComponent.bestAttackToEquip != attackComponent.equippedAttack)
                {
                    col = Color.white;
                    col.a = 0.5f;
                    Gizmos.color = col;
                    Gizmos.DrawCube(attackComponent.bestAttackToEquip.attackDirection * attackComponent.bestAttackToEquip.range, attackComponent.bestAttackToEquip.hitBoxSize * 2.0f);
                }
            }
        }
    }

}
