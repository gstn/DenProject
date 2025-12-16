using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum MovementModeEnum { Free, Lock, Fall }

public struct MoveInputData
{
    public Vector3 moveInput;
    public Vector3 forward;
    public bool wantRun;

};
public class MoveComponent : BaseComponent
{

    private Transform _ownerTransform;
    private Animator _ownerAnimator;
    private Collider _ownerMainCollider;
    private MovementModeEnum _movementMode = MovementModeEnum.Free;
    private MoveComponentConfig _moveConfig;
    public Vector3 velocityAlongAxis;
    private Vector3 _currentMoveSpeedVector = new Vector3();
    private Vector3 _currentMoveSpeedVectorSmoothVelocity = Vector3.zero;
    private Vector3 _inputMoveDir;
    private Vector3 _cameraForward;


    private float _rotationVelocity;
    private float _currentVelocity; //unused
    private float _currentMoveSpeed;
    private bool _wantToRun = false;
    private bool _isFalling = false;

    private Vector3 gravityDir;

    private int _jumpIndex = 0;
    public float rayLength = 100.0f;
    private const float _skinWidth = 0.015f;


    public int horizontalRayCount = 5;
    public int verticalRayCount = 5;
    public int depthRayCount = 5;

    float horizontalRaySpacing;
    float verticalRaySpacing;
    float depthRaySpacing;

    BoxCollider2D collider;
    Bounds ownerBounds;
    RaycastOrigins raycastOrigins;

    public MovementModeEnum MovementMode { get => _movementMode; set => _movementMode = value; }
    public Vector3 FacingDirection { get => _cameraForward; set => _cameraForward = value; }
    public Vector3 MoveDirection { get => _inputMoveDir; set => _inputMoveDir = value; }

    public bool IsFalling { get => _movementMode == MovementModeEnum.Fall; }

    public MoveComponent(BaseCharacter owner) : base(owner)
    {
        //this.ownerMainCollider = owner.GetComponent<CapsuleCollider>();
    }

    public void Init(MoveComponentConfig config)
    {
        this._ownerTransform = GetOwner().transform;
        this._ownerMainCollider = owner.GetComponent<Collider>();
        this.ownerBounds = new Bounds(_ownerMainCollider.bounds.center - _ownerTransform.position, _ownerMainCollider.bounds.size);
        this._ownerAnimator = owner.GetComponent<Animator>();
        this._moveConfig = config;
        CalculateRaySpacing();
        if (_moveConfig != null)
        {
            owner.RegisterComponentUpdate(this);
        }

    }
    public override void OnComponentUpdate(float deltaTime)
    {
        Vector2 moveAction = Vector2.zero;
        moveAction = InputManager.Instance.GetActionValueAsVector2(InputActionType.Move);
        
        _inputMoveDir.x = moveAction.x;
        _inputMoveDir.z = moveAction.y;

        _wantToRun = InputManager.Instance.IsActionActive(InputActionType.Rush) && _movementMode == MovementModeEnum.Free;

        bool isLockActionActive = InputManager.Instance.IsActionActive(InputActionType.Lock);
        float cameraSwitchTarget = InputManager.Instance.GetActionValueAsVector2(InputActionType.Camera).y;
        bool isFalling = Mathf.Abs(velocityAlongAxis.y) > 0.05f;

        _movementMode = (isFalling) ? MovementModeEnum.Fall : ((isLockActionActive) ? MovementModeEnum.Lock : MovementModeEnum.Free);

        
        Jump();
        
        Move();
    }
    public void Move( float yRotationOffset = 0.0f)
    {

        if (_moveConfig != null)
        {
            Vector3 relativeForwardDirection = _cameraForward;
            bool isLockActionActive = InputManager.Instance.IsActionActive(InputActionType.Lock);
            _movementMode = (isLockActionActive) ? MovementModeEnum.Lock : MovementModeEnum.Free;
            _wantToRun = _movementMode == MovementModeEnum.Free && _inputMoveDir.y > 0.5f;
            //Setup player move direction according to inputs
            Vector3 inputMoveDir = new Vector3(_inputMoveDir.x, .0f, _inputMoveDir.z);
            _inputMoveDir.Normalize();
            Vector3 gravityDir = GravityManagerScript.Instance.GetGravityDirection(this._ownerTransform);

            //orient player up according to gravity direction
            Quaternion targetRotationQuat = Quaternion.FromToRotation(_ownerTransform.up, -gravityDir) * _ownerTransform.rotation;
            _ownerTransform.rotation = Quaternion.Slerp(_ownerTransform.rotation, targetRotationQuat, 20 * Time.deltaTime);

            //compute move direction, according to relativeForwardDirection and input axis
            //project move direction onto move plan
            Vector3 facingDir = (Vector3.ProjectOnPlane(relativeForwardDirection, _ownerTransform.up)).normalized;
            //find rotation according to move input
            float targetRotation = Mathf.Atan2(_inputMoveDir.x, _inputMoveDir.z) * Mathf.Rad2Deg + yRotationOffset;
            //Find in what direction we should go, using move input and according the direction 
            Vector3 worldMoveDir = Quaternion.AngleAxis(targetRotation, _ownerTransform.up) * facingDir;

            //Keep current rotation if no inputs and smooth rotation movement
            if (_inputMoveDir.magnitude > 0)
            {
                Quaternion moveFacingRotation = _ownerTransform.rotation;
                if (_movementMode == MovementModeEnum.Free)
                {
                    //rotate owner toward move direction
                    moveFacingRotation = Quaternion.LookRotation(worldMoveDir, _ownerTransform.up);

                }
                else if(_movementMode == MovementModeEnum.Lock)
                {
                    moveFacingRotation = Quaternion.LookRotation(relativeForwardDirection, _ownerTransform.up) ;
                }

                _ownerTransform.rotation = Quaternion.Slerp(_ownerTransform.rotation, moveFacingRotation, _moveConfig.rotationSmoothDelay);
                _ownerTransform.rotation = moveFacingRotation;
            }

            //Debug.DrawLine(ownerTransform.position, ownerTransform.position + worldMoveDir * _currentMoveSpeed, Color.cyan);
            //Debug.DrawLine(ownerTransform.position, ownerTransform.position + relativeForwardDirection * 5.0f, Color.black);
            //Debug.DrawLine(ownerTransform.position, ownerTransform.position + facingDir * 5.0f, Color.grey);

            //Debug.DrawLine(ownerTransform.position, ownerTransform.position + gravityDir * 1.0f, Color.magenta);
            if (_movementMode == MovementModeEnum.Free)
            {
                float targetMoveSpeed = ((_wantToRun) ? _moveConfig.runSpeed : _moveConfig.walkSpeed) * Mathf.Min(_inputMoveDir.magnitude, 1.0f);
                //Smooth transition between each move speed
                _currentMoveSpeed = Mathf.SmoothDamp(_currentMoveSpeed, targetMoveSpeed, ref _currentVelocity, _moveConfig.moveSmoothDelay);
                velocityAlongAxis.z = _currentMoveSpeed * Time.deltaTime;
                velocityAlongAxis.x = 0.0f;
            }
            else if( _movementMode == MovementModeEnum.Lock)
            {
                Vector3 targetMoveSpeed = new Vector3(_inputMoveDir.x, 0.0f, _inputMoveDir.z);
                targetMoveSpeed = ((_wantToRun) ? _moveConfig.runSpeed : _moveConfig.walkSpeed) * _inputMoveDir.normalized;

                _currentMoveSpeedVector = Vector3.SmoothDamp(_currentMoveSpeedVector, targetMoveSpeed, ref _currentMoveSpeedVectorSmoothVelocity, _moveConfig.moveSmoothDelay);

                velocityAlongAxis.x = _currentMoveSpeedVector.x * Time.deltaTime;
                velocityAlongAxis.z = _currentMoveSpeedVector.z * Time.deltaTime;
            }
            //velocityAlongAxis *= GetCurrentSpeedModifier();
            velocityAlongAxis.y += (-9.81f) * Time.deltaTime;

            UpdateRaycastOrigins();

            Fall(ref velocityAlongAxis);
            //ownerTransform.gameObject.GetComponent<Rigidbody>().AddForce(10 * gravityDir);
            _isFalling = Mathf.Abs(velocityAlongAxis.y) > 0.05f;
            _movementMode = _isFalling ? MovementModeEnum.Fall : _movementMode;
            if (velocityAlongAxis.magnitude > float.Epsilon)
            {
                Vector3 moveVelocity = 
                    _ownerTransform.right * velocityAlongAxis.x +
                    _ownerTransform.up * velocityAlongAxis.y +
                    _ownerTransform.forward * velocityAlongAxis.z;

                _ownerTransform.Translate(moveVelocity, Space.World);
            }
            else
            {
                if(_inputMoveDir.magnitude > float.Epsilon && _inputMoveDir.y < float.Epsilon)
                {
                    Debug.Log("Blocked");
                }
            }

            if (this._ownerAnimator != null)
            {
                /**** BlendTree Setup params ****/
                //moveSpeedPercent = 0.0 -> Idle
                //moveSpeedPercent = 0.5 -> Walk
                //moveSpeedPercent = 1.0 -> Run
                // smoothing transition between animations
                Vector2 floorVelocity = new Vector2(velocityAlongAxis.x, velocityAlongAxis.z);
                this._ownerAnimator.SetFloat(_moveConfig.moveSpeedAnimatorKey, ((_wantToRun) ? 1.0f : 0.6f) * floorVelocity.magnitude);//, _moveConfig.moveSmoothDelay, Time.deltaTime) ;
                this._ownerAnimator.SetFloat(_moveConfig.moveInputXAnimatorKey, _inputMoveDir.x);
                this._ownerAnimator.SetFloat(_moveConfig.moveInputYAnimatorKey, _inputMoveDir.y);
                this._ownerAnimator.SetBool("isFalling", Mathf.Abs(velocityAlongAxis.y) > 0.05f);
            }
        }
        else
        {
            Debug.LogWarning("No Move config found");
        }
    }

    public float GetCurrentSpeedModifier()
    {
        switch (_movementMode)
        {
            case MovementModeEnum.Free:
                return 1.0f;
            case MovementModeEnum.Lock:
                return 0.8f;
            case MovementModeEnum.Fall:
                return 0.1f;
            default:
                return 0.0f;
        }

    }

    public float GetMaxMoveSpeed()
    {
        return _wantToRun ? _moveConfig.runSpeed : _moveConfig.walkSpeed;
    }

    public float GetCurrentMoveSpeed()
    {
        return velocityAlongAxis.magnitude;
    }

    public void Jump()
    {
        if(!_isFalling)
        {
            _jumpIndex = 0;
        }
        if (InputManager.Instance.IsActionActive(InputActionType.Jump))
        {
            if (_jumpIndex < _moveConfig.jumpDatas.Count)
            {
                JumpData jumpData = _moveConfig.jumpDatas[_jumpIndex];
                //velocityAlongAxis.y += 80 * Time.deltaTime;
                //_jumpIndex++;
                Debug.Log("Jump index "+_jumpIndex);
            }
        }
    }

    public void SetMoveInputData(MoveInputData moveInputData)
    {
        _wantToRun = moveInputData.wantRun;
        _inputMoveDir = moveInputData.moveInput;
    }


    public void Fall(ref Vector3 velocity)
    {

        float directionY = Mathf.Sign(velocity.y);
        float rayLength = Mathf.Abs(velocity.y) + _skinWidth;
        //floor
        for (int i = 0; i < horizontalRayCount; i++)
        {
            for (int j = 0; j < depthRayCount; j++)
            {
                Vector3 rayOrigin = (directionY == -1) ? raycastOrigins.bottomBackLeft : raycastOrigins.topBackLeft;
                rayOrigin += _ownerTransform.right * (horizontalRaySpacing * i);
                rayOrigin += _ownerTransform.forward * (depthRaySpacing * j);
                RaycastHit hitInfo = new RaycastHit();

                bool hit = Physics.Raycast(rayOrigin, _ownerTransform.up * directionY, out hitInfo, rayLength, LayerMask.GetMask("Walkable"));

                Debug.DrawRay(rayOrigin, _ownerTransform.up * directionY * rayLength, Color.red);

                if (hit)
                {
                    velocity.y = (hitInfo.distance - _skinWidth) * directionY;
                    rayLength = hitInfo.distance;
                }
            }
        }

        //front
        float directionZ = Mathf.Sign(velocity.z);
        rayLength = Mathf.Abs((_ownerTransform.forward * velocity.z).magnitude) + _skinWidth;

        for (int i = 0; i < horizontalRayCount; i++)
        {
            for (int j = 0; j < verticalRayCount; j++)
            {
                Vector3 rayOrigin = raycastOrigins.bottomFrontLeft;
                rayOrigin += _ownerTransform.right * (horizontalRaySpacing * i );
                rayOrigin += _ownerTransform.up * (verticalRaySpacing * j );
                RaycastHit hitInfo = new RaycastHit();

                bool hit = Physics.Raycast(rayOrigin, _ownerTransform.forward * directionZ, out hitInfo, rayLength, LayerMask.GetMask("Walkable"));

                Debug.DrawRay(rayOrigin, _ownerTransform.forward * directionZ * rayLength, Color.green);

                if (hit)
                {
                    velocity.z = (hitInfo.distance - _skinWidth);
                    rayLength = hitInfo.distance;
                }
            }
        }

    }

    void VerticalCollisions(ref Vector3 velocity)
    {
      
    }

    void UpdateRaycastOrigins()
    {
        Bounds bounds = ownerBounds;
        bounds.Expand(_skinWidth * -2);

        raycastOrigins.bottomBackLeft = _ownerTransform.localToWorldMatrix.MultiplyPoint(new Vector3(bounds.min.x, bounds.min.y, bounds.min.z));
        raycastOrigins.bottomBackRight = _ownerTransform.localToWorldMatrix.MultiplyPoint(new Vector3(bounds.max.x, bounds.min.y, bounds.min.z));
        raycastOrigins.bottomFrontLeft = _ownerTransform.localToWorldMatrix.MultiplyPoint(new Vector3(bounds.min.x, bounds.min.y, bounds.max.z));
        raycastOrigins.bottomFrontRight = _ownerTransform.localToWorldMatrix.MultiplyPoint(new Vector3(bounds.max.x, bounds.min.y, bounds.max.z));

        Debug.DrawLine(raycastOrigins.bottomBackLeft, raycastOrigins.bottomBackRight, Color.cyan);
        Debug.DrawLine(raycastOrigins.bottomBackLeft, raycastOrigins.bottomFrontLeft, Color.cyan);
        Debug.DrawLine(raycastOrigins.bottomFrontLeft, raycastOrigins.bottomFrontRight, Color.cyan);
        Debug.DrawLine(raycastOrigins.bottomFrontRight, raycastOrigins.bottomBackRight, Color.cyan);


        raycastOrigins.topBackLeft = _ownerTransform.localToWorldMatrix.MultiplyPoint(new Vector3(bounds.min.x, bounds.max.y, bounds.min.z));
        raycastOrigins.topBackRight = _ownerTransform.localToWorldMatrix.MultiplyPoint(new Vector3(bounds.max.x, bounds.max.y, bounds.min.z));
        raycastOrigins.topFrontLeft = _ownerTransform.localToWorldMatrix.MultiplyPoint(new Vector3(bounds.min.x, bounds.min.y, bounds.min.z));
        raycastOrigins.topFrontRight = _ownerTransform.localToWorldMatrix.MultiplyPoint(new Vector3(bounds.max.x, bounds.min.y, bounds.min.z));

    }

    void CalculateRaySpacing()
    {
        Bounds bounds = _ownerMainCollider.bounds;
        bounds.Expand(_skinWidth * -2);

        horizontalRayCount = Mathf.Clamp(horizontalRayCount, 2, int.MaxValue);
        verticalRayCount = Mathf.Clamp(verticalRayCount, 2, int.MaxValue);
        depthRayCount = Mathf.Clamp(depthRayCount, 2, int.MaxValue);

        horizontalRaySpacing = bounds.size.x / (horizontalRayCount - 1);
        verticalRaySpacing = bounds.size.y / (verticalRayCount - 1);
        depthRaySpacing = bounds.size.z / (depthRayCount - 1);
    }

    struct RaycastOrigins
    {
        public Vector3 topBackLeft, topBackRight;
        public Vector3 topFrontLeft, topFrontRight;
        public Vector3 bottomBackLeft, bottomBackRight;
        public Vector3 bottomFrontRight, bottomFrontLeft;
    }

}
