using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AttackPhase : int { BuildUp, Strike, Release, NotAttacking }

public class AttackComponent :  BaseComponent
{
    public AttackData equippedAttack;
    public AttackData bestAttackToEquip;

    public List<AttackEntry> availableAttacks = new List<AttackEntry>();
    public int attackStartFrame = 0;
    public int currentHitPerformed = 0;
    private List<BaseCharacter> _targetList = new List<BaseCharacter>();

    public AttackComponent(BaseCharacter owner) : base(owner)
    {
        owner.RegisterComponentUpdate(this);
    }

    public void Init(List<AttackEntryData> attacks)
    {
        foreach(AttackEntryData attackEntryData in attacks)
        {
            availableAttacks.Add(new AttackEntry(attackEntryData.attack, attackEntryData.cooldown));
        }
    }

    public void Init(List<AttackData> attacks)
    {
        foreach (AttackData attackData in attacks)
        {
            availableAttacks.Add(new AttackEntry(attackData));
        }
    }

    public BaseCharacter GetTarget()
    {
        //clean me
        return _targetList.Count > 0 ? _targetList[0] : null;
    }

    public List<BaseCharacter> GetCharacterInAttackRange(AttackData attack)
    {
        LayerMask mask = LayerMask.GetMask("Attackable");
        Transform ownerTransform = GetOwner().transform;
        List<BaseCharacter> charactersInRange = new List<BaseCharacter>();
        if (attack != null)
        {
            if (ownerTransform != null)
            {
                Collider[] colliders = Physics.OverlapBox(ownerTransform.position + ownerTransform.rotation * attack.attackDirection * attack.range, attack.hitBoxSize, ownerTransform.rotation, mask.value);
                if (colliders.Length > 0)
                {
                    for (int i = 0; i < colliders.Length; i++)
                    {
                        if (colliders[i].gameObject != owner.gameObject)
                        {
                            BaseCharacter victim = colliders[i].GetComponent<BaseCharacter>();
                            if (victim != null)
                            {
                                charactersInRange.Add(victim);
                            }
                        }
                    }
                }
            }
            else
            {
                Debug.Log("No valid owner transform! ");
            }
        }

        return charactersInRange;
    }

    public AttackPhase GetAttackPhase()
    {
        int currentFrameCount = Time.frameCount;
        if (equippedAttack != null)
        {
            if (currentFrameCount < attackStartFrame + equippedAttack.buildUpFrame)
            {
                return AttackPhase.BuildUp;
            }
            else if (currentFrameCount < attackStartFrame + equippedAttack.buildUpFrame + equippedAttack.strikeWindow)
            {
                return AttackPhase.Strike;
            }
            else if (currentFrameCount < attackStartFrame + equippedAttack.buildUpFrame + equippedAttack.strikeWindow + equippedAttack.releaseFrame)
            {
                return AttackPhase.Release;
            }
            else if (currentFrameCount >= attackStartFrame + equippedAttack.attackFrameDuration)
            {
                return AttackPhase.NotAttacking;
            }
        }
        return AttackPhase.NotAttacking;
    }

    public void LaunchAttack()
    {
        attackStartFrame = Time.frameCount;
        Animator ownerAnimator = owner.GetComponent<Animator>();
    }

    public bool HasEquippedAttack()
    {
        return equippedAttack != null;
    }

    public bool IsAttackAvailable(AttackData attack)
    {
        foreach (AttackEntry attackEntry in availableAttacks)
        {
            if(attackEntry.attack == attack)
            {
                return Mathf.Approximately(attackEntry.currentCooldown, 0.0f);
            }
        }

        return false;
    }

    public override void OnComponentUpdate(float deltaTime)
    {
        bestAttackToEquip = GetOwner().GetBestAttack();
        if (GetAttackPhase() == AttackPhase.NotAttacking && IsAttackAvailable(bestAttackToEquip))
        {
            equippedAttack = bestAttackToEquip;
            attackStartFrame = 0;
            currentHitPerformed = 0;
        }

        if (equippedAttack != null)
        {
            _targetList = GetCharacterInAttackRange(equippedAttack);

            if (GetAttackPhase() == AttackPhase.Strike)
            {
                if (_targetList != null)
                {
                    //hit already performed ?
                    if (currentHitPerformed < equippedAttack.hitNumber)
                    {
                        foreach (BaseCharacter target in _targetList)
                        {
                            target.GetHitComponent().OnHitDetectedEvent.Invoke(this.owner);
                        }
                        currentHitPerformed++;

                    }
                }
            }
            else if (GetAttackPhase() == AttackPhase.Release)
            {
                //establish cooldown if needed (no cooldown for player)
                for ( int i = 0; i < availableAttacks.Count; i++)
                {
                    if (availableAttacks[i].attack == equippedAttack)
                    {
                        availableAttacks[i].currentCooldown = Random.Range(availableAttacks[i].cooldown.min, availableAttacks[i].cooldown.max);
                        break;
                    }
                }
            }
        }



        //decrease attack cooldown
        for (int i = 0; i < availableAttacks.Count; i++)
        {
            if (availableAttacks[i].currentCooldown > 0.0f)
            {
                availableAttacks[i].currentCooldown -= Time.deltaTime;
                availableAttacks[i].currentCooldown = Mathf.Max(0.0f, availableAttacks[i].currentCooldown);
            }
        }
    }

    public bool CanAttack()
    {
        return equippedAttack != null && IsAttackAvailable(equippedAttack);
    }
}
