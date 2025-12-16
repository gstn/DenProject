using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;



[System.Serializable]
public class CharacterOverlapEvent : UnityEvent<TriggerVolumeScript, bool> {}

public class CharacterControllerScript : BaseCharacter
{
    //TODO make combat stat scriptable object
    [SerializeField]
    private int _maxHealth = 10;
    [SerializeField]
    private int _maxWaterTankCapacity = 100;

    public Transform cameraRootTranform;
    public CameraConfig cameraConfig;
    public ThirdPersonCameraComponent thirdCameraComponent;
    public AttackListData availableAttack;
    public PlayerHUDManager playerHUDManager;

    public WaterTanksComponent waterTankComponent;
    public List<WaterTanksComponent> extraWaterTanks;

    public AttackData bestAttack;

    public CharacterOverlapEvent OnCharacterOverlapEvent;

    private Vector3 moveInput;

    public CharacterControllerScript() : base()
    {
        waterTankComponent = new WaterTanksComponent(this, _maxWaterTankCapacity);
        extraWaterTanks = new List<WaterTanksComponent>();
        thirdCameraComponent = new ThirdPersonCameraComponent(this);

    }


    public override void Awake()
    {
        //base.Awake();
        Init();
    }

    public override void Init()
    {
        base.Init();
        //register to the world
        WorldManager.Instance.RegisterPlayer(this.gameObject);

        attackComponent.Init(availableAttack.GetAttackList());
        if (thirdCameraComponent != null)
        {
            thirdCameraComponent.Init(cameraConfig, cameraRootTranform, this.transform);
        }

        if (healthComponent != null)
        {
            healthComponent.Init(_maxHealth);
        }

        //find PlayerHUDManager if not specify in inspector
        if (playerHUDManager == null)
        {
            playerHUDManager = GameObject.FindObjectOfType<PlayerHUDManager>();
        }

        //Init HUD
        if (playerHUDManager != null)
        {

            playerHUDManager.InitHealthHUD(healthComponent);

            if (waterTankComponent != null)
            {
                playerHUDManager.AddWaterTankUI(waterTankComponent);
            }
        }
        else
        {
            Debug.LogWarning("No PlayerHUDManager Found!");
        }

        OnCharacterOverlapEvent.AddListener((triggerScript, bIsEntering) =>
        {
            waterTankComponent.OnSafeZoneOverlappingEventChanged(bIsEntering);
        });
    }


    public void Start()
    {


    }

    /*public void Update()
    {

        Vector2 moveAction = Vector2.zero;

        //Get player move inputs
        if (attackComponent.GetAttackPhase() == AttackPhase.NotAttacking)
        {
            moveAction = InputManager.Instance.GetActionValueAsVector2(InputActionType.Move);
        }

        

        float cameraSwitchTarget = InputManager.Instance.GetActionValueAsVector2(InputActionType.Camera).y;
        bool isFalling = moveComponent.IsFalling;
        bool isLockActionActive = InputManager.Instance.IsActionActive(InputActionType.Lock);

       // moveComponent.MovementMode  = (moveComponent.IsFalling) ? MovementModeEnum.Fall : ((isLockActionActive) ? MovementModeEnum.Lock : MovementModeEnum.Free);
       // moveComponent.MoveDirection = moveInput;
        MoveInputData moveInputData = new MoveInputData();
        moveInputData.moveInput.x = moveAction.x;
        moveInputData.moveInput.z = moveAction.y;
        moveComponent.SetMoveInputData(moveInputData);
    }*/

    // Update is called once per frame
    public void FixedUpdate()
    {
        Vector3 relativeForward = thirdCameraComponent.GetLookAtDir(); 
        float yRotationOffset = (InputManager.Instance.IsActionActive(InputActionType.Lock)) ? Mathf.Atan2(moveInput.x, moveInput.z) * Mathf.Rad2Deg : 0.0f;
        bool bWantToJump = InputManager.Instance.IsActionActive(InputActionType.Jump);
        //moveComponent.Move(moveInput, relativeForward, yRotationOffset);
        //thirdCameraComponent.OnComponentUpdate(Time.fixedDeltaTime);
        Vector2 moveAction = Vector2.zero;

        //Get player move inputs
        if (attackComponent.GetAttackPhase() == AttackPhase.NotAttacking)
        {
            moveAction = InputManager.Instance.GetActionValueAsVector2(InputActionType.Move);
        }
        MoveInputData moveInputData = new MoveInputData();
        moveInputData.moveInput.x = moveAction.x;
        moveInputData.moveInput.z = moveAction.y;
        moveInputData.forward = relativeForward;
        moveComponent.SetMoveInputData(moveInputData);

    }

    public override void OnUpdate(float fDeltaTime)
    {
        base.OnUpdate(fDeltaTime);
        bool wantToAttack = false;
        //Set attack according to input action done
        foreach(AttackListEntry entry in availableAttack.attackList)
        {
            if (Input.GetButtonUp(entry.key))
            {
                wantToAttack = true;
                bestAttack = entry.attack;
                break;
            }
        }
       
        if(wantToAttack)
        {
            attackComponent.LaunchAttack();
        }
    }

    public override AttackData GetBestAttack()
    {
        return bestAttack;
    }

    public override void OnHealthChanged(int currentHealth, int prevHealth)
    {
        base.OnHealthChanged(currentHealth, prevHealth);
    }

    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        if (true)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + transform.right);
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, transform.position + transform.up);
        }
    }

    private void OnGUI()
    {
        if (true)
        {
            GUIStyle guiStyle = new GUIStyle();
            int padding = 10;
            guiStyle.fontSize = 10;
            GUI.color = Color.white;
            int width = 500;
            int yDelta = 0;
            yDelta += padding;
            Vector2 floorVelocity = new Vector2(moveComponent.velocityAlongAxis.x, moveComponent.velocityAlongAxis.z);
            //floorVelocity.Normalize();
            
            GUI.Label(new Rect(10, yDelta, width, yDelta + padding), "Velocity input:"+moveComponent.velocityAlongAxis, guiStyle);
            yDelta += padding;
            GUI.Label(new Rect(10, yDelta, width, yDelta + padding), "move input:(" + Input.GetAxisRaw("Horizontal").ToString("n3") + ", " + Input.GetAxisRaw("Vertical").ToString("n3")+")", guiStyle);
            yDelta += padding;
            GUI.Label(new Rect(10, yDelta, width, yDelta + padding), "movement mode:(" +moveComponent.MovementMode+ ")", guiStyle);
        }
    }

    public override void OnDeathDetected()
    {
        base.OnDeathDetected(); 
    }
}
