using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using TarodevController;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    private PlayerInput _playerInput;
    public Rigidbody2D _rb;
    private CapsuleCollider2D _col;
    [SerializeField] CircleCollider2D hitStunBall;
    public Vector2 _moveInput;
    public int _playerDirection = 1;
    private Vector2 _frameVelocity;
    private float _ControllerMove;
    [SerializeField] private ScriptableStats _stats;

    [SerializeField] AnimationChecker _AnMchecker;  


    [SerializeField] private Animator _animator;

    [SerializeField] HealthBar HealthBar;

    private bool _grounded;
    
    public bool isPaused;

    public bool isNearPlatform;
    public event Action<bool, float> GroundedChanged;
    public event Action Jumped;
    private bool _cachedQueryStartInColliders;

    private bool dropping;
    private bool _jumpToConsume;
    private bool _bufferedJumpUsable;
    private bool _endedJumpEarly;
    private bool _coyoteUsable;
    private float _timeJumpWasPressed;
    private float _frameLeftGrounded = float.MinValue;
    private float _time;
    private bool _hasJumped;
    private bool _holdDown;
    private bool _controllerDown = false;
    private bool _controllerUp = false;
    private bool _controllerDown2 = false;
    private bool _controllerDown3 = false;
    private bool _hasEntered;

    private bool canDash = true;
    private bool isDashing;
    private float isDashingClock;
    private float dashWait = .2f;
    private float attackMovementBuffer;
    private float dashingTime = 0.2f;
    private float HorizonalDashPower = 40f;
    private float VerticalDashPower = 40f;
    private float v;
    private bool _attacking;
    private bool _disableCol = true;
    private bool first = true;

    private float jumpBufferTime = 0.2f;
    private float jumpBufferCounter;
    private bool _holdUp;

    private float platformTime = 0.2f;

    private float doublePress = 0.3f;
    private float doublePressc = 0.3f;

    private string scheme;

    [SerializeField] private TrailRenderer _trail;

    [SerializeField] GameObject main;

    SpriteRenderer spriteRenderer;

    [SerializeField] GameObject opponent;

    private float groundDeceleration;

    public int maxHeath = 100;
    public int currrentHealth;
    public float KBForceH;
    public float KBForceV;
    public float KBCounter;
    public float KBTotalTime;
    public float OGhitStun;
    public float HitStun;
    public int damageAmount;
    public bool wall = false;
    public bool hit = false;
    public bool KnockFromRight;
    public Vector2 oldRbVel;
    Renderer _topWallColor;
    Renderer _bottomWallColor;
    Renderer _leftWallColor;
    Renderer _rightWallColor;
    Renderer _box;
    public KnockbackHitboxCalc kb;
    GameObject fake;
    MeshRenderer RightWall;
    MeshRenderer LeftWall;
    MeshRenderer TopWall;
    MeshRenderer BottomWall;
    public Material BrokenGlass;


    [SerializeField] GameObject fireBall;
    [SerializeField] Transform launchPoint;

    private bool isCastingFireball;
    private bool hasCastFireball;

    private List<GameObject> activeFireballs = new List<GameObject>();
    [SerializeField] private int maxFireballs = 1;
    private int visibleFireballs;

    private bool isSpecialHeld = false;
    private float heldSpecialFor = 0f;
    [SerializeField] private float chargeThreshold = 0.3f;

    [SerializeField] private float minChargeTime = 0.5f;

    private bool _special;
    private bool pressingSpecial;

    private bool cancelNormal;
    private float cancelTimer;



    private bool HasBufferedJump => _bufferedJumpUsable && _time < _timeJumpWasPressed + _stats.JumpBuffer;
    private bool CanUseCoyote => _coyoteUsable && !_grounded && _time < _frameLeftGrounded + _stats.CoyoteTime;

    private void Awake()
    {
        _col = GetComponent<CapsuleCollider2D>();
        _rb = GetComponent<Rigidbody2D>();
        _playerInput = GetComponent<PlayerInput>();

        groundDeceleration = _stats.GroundDeceleration;

        currrentHealth = maxHeath;
        HealthBar.SetMaxHealth(maxHeath);

        _cachedQueryStartInColliders = Physics2D.queriesStartInColliders;
        _trail.emitting = false;
        main.SetActive(false);

        fake = GameObject.Find("fakeknock");
        kb = fake.GetComponent<KnockbackHitboxCalc>();
        StartCoroutine(Drop());

        RightWall = GameObject.Find("BottomMirror (3)").GetComponent<MeshRenderer>();
        TopWall = GameObject.Find("BottomMirror (2)").GetComponent<MeshRenderer>();
        LeftWall = GameObject.Find("BottomMirror (1)").GetComponent<MeshRenderer>();
        BottomWall = GameObject.Find("BottomMirror").GetComponent<MeshRenderer>();


    }

    void Update()
    {
        
        
        cancelTimer -= Time.deltaTime;
        if(cancelTimer < 0)
        {
            cancelNormal = false;
        }
        Debug.Log(cancelNormal);

        if (main.activeInHierarchy == false)
        {
            Time.timeScale = 1;
        }
        AttackCheck();
        if (_AnMchecker.launchBigFireball == true)
        {
            LaunchBigFireball();
            _animator.SetBool("isSpecial", false);
            _AnMchecker.AnimationEnd = true;
            _special = false;
            _AnMchecker.launchSmallFireball = false;
            _AnMchecker.launchBigFireball = false;
            AttackEnd();
        }
        if (pressingSpecial == false)
        {

            if (_AnMchecker.launchSmallFireball == true)
            {
                LaunchSmallFireball();
                _animator.SetBool("isSpecial", false);
                _AnMchecker.AnimationEnd = true;
                _special = false;
                _AnMchecker.launchSmallFireball = false;
                _AnMchecker.launchBigFireball = false;
                AttackEnd();

            }
        }
        
        activeFireballs.RemoveAll(fb => fb == null);

        visibleFireballs = activeFireballs.Count(fb => fb != null && fb.activeInHierarchy);

        if (_playerInput != null)
        {
            
            scheme = _playerInput.currentControlScheme;
            if (scheme == "Gamepad")
            {
                
            }
            else
            {
               
            }
        }


        if (_grounded == true)
            canDash = true;

        

    }
    public void FirstEnableCollisions()
    {
        Physics2D.IgnoreCollision(_col, _platform, false);
        Physics2D.IgnoreCollision(_col, _platform2, false);
        Physics2D.IgnoreCollision(_col, _platform3, false);
        Physics2D.IgnoreCollision(_col, _platform4, false);
        Physics2D.IgnoreCollision(_col, _platform5, false);
        first = false;
        _disableCol = true;
    }
    public void EnableCollisions()
    {
        Physics2D.IgnoreCollision(_col, _platform, false);
        Physics2D.IgnoreCollision(_col, _platform2, false);
        Physics2D.IgnoreCollision(_col, _platform3, false);
        Physics2D.IgnoreCollision(_col, _platform4, false);
        Physics2D.IgnoreCollision(_col, _platform5, false);
        _disableCol = true;
    }
    public void DisableCollisions()
    {

        _disableCol = false;
        Physics2D.IgnoreCollision(_col, _platform, true);
        Physics2D.IgnoreCollision(_col, _platform2, true);
        Physics2D.IgnoreCollision(_col, _platform3, true);
        Physics2D.IgnoreCollision(_col, _platform4, true);
        Physics2D.IgnoreCollision(_col, _platform5, true);
        Physics2D.IgnoreCollision(hitStunBall, _platform, true);
        Physics2D.IgnoreCollision(hitStunBall, _platform2, true);
        Physics2D.IgnoreCollision(hitStunBall, _platform3, true);
        Physics2D.IgnoreCollision(hitStunBall, _platform4, true);
        Physics2D.IgnoreCollision(hitStunBall, _platform5, true);
    }

    [SerializeField] BoxCollider2D _platform;
    [SerializeField] BoxCollider2D _platform2;
    [SerializeField] BoxCollider2D _platform3;
    [SerializeField] BoxCollider2D _platform4;
    [SerializeField] BoxCollider2D _platform5;
    public bool isOnPlatform;


    void FixedUpdate()
    {
        
        
        
        if (_animator.GetBool("isSpecial") == true)
        {
            _frameVelocity = Vector2.zero;
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        if (scheme == "Gamepad")
        {
            v = Input.GetAxisRaw("Vertical");
        }
        if (KBCounter < 0)
        {
            CheckCollisions();
            HandleGravity();
            HandleJump();
            if (jumpBufferTime > 0 && (_grounded || CanUseCoyote))
            {
                ExecuteJump();
                jumpBufferTime = 0; 
                _hasJumped = true;
            }


            ApplyMovement();
            HandleDirection();
            ApplyAnimation();
            changeFriction();
            ControllerIssues();
            if (!_attacking && dashWait < 0 && attackMovementBuffer < 0)
            {
                flip();
            }
        }
        doublePress -= Time.deltaTime;
        doublePressc -= Time.deltaTime;
        jumpBufferTime -= Time.deltaTime;
        _time += Time.deltaTime;
        attackMovementBuffer -= Time.deltaTime; 
        dashWait -= Time.deltaTime;

        isDashingClock -= Time.deltaTime;

       

        ApplyAnimation();
        BackupKnockbackOffWall();
        ColorChanging();
        KnockbackEntity();
        if (HitStun < 0)
        {
            KBCounter -= Time.deltaTime;
            KBTotalTime += Time.deltaTime;
        }
        if (_special)
        {
            _rb.linearVelocity = new Vector2(0, 0);
            hasCastFireball = true;
        }
    }

    // Movement + Game Mecanics
    #region

    void flip()
    {
        if (_moveInput.x > 0.1f)
        {
            _playerDirection = -1;
        }
        else if (_moveInput.x < -0.1f)
        {
            _playerDirection = 1;
        }
        else if (_moveInput.x < .1f || _moveInput.x > -.1f)
        {

        }
        transform.localScale = new Vector3(_playerDirection, 1, 1);
    }
    private void changeFriction() // fix this, want it so that down dash is strong for movmeent but nerf the way that side dash makes the player move a lot
    {
        if (isDashingClock > 0 && (_frameVelocity.x > 14 || _frameVelocity.x < -14))
        {
            groundDeceleration = 20;
        }
        else
        {
            groundDeceleration = 100;
        }
    }
    private void HandleDirection()
    {
        if (_moveInput.x == 0)
        {
            var deceleration = 0f;
            if (_grounded == true)
            {
                deceleration = groundDeceleration;
                _frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, 0, deceleration * Time.fixedDeltaTime);

            }
            else
            {
                deceleration = _stats.AirDeceleration;
                _frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, 0, deceleration * Time.fixedDeltaTime);

            }
        }
        else
        {
            _frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, _moveInput.x * _stats.MaxSpeed, _stats.Acceleration * Time.fixedDeltaTime);
        }
    }
    private void CheckCollisions()
    {
        Physics2D.queriesStartInColliders = false;

        // Ground and Ceiling
        bool groundHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.down, _stats.GrounderDistance, ~_stats.PlayerLayer);
        bool platformHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.down, _stats.GrounderDistance, ~_stats.PlayerLayer);
        // bool ceilingHit = Physics2D.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.up, _stats.GrounderDistance, ~_stats.PlayerLayer);

        // Hit a Ceiling
        //if (ceilingHit && ) _frameVelocity.y = Mathf.Min(0, _frameVelocity.y);

        // Landed on the Ground
        if (!_grounded && groundHit && !isNearPlatform)
        {
            _grounded = true;
            hasCastFireball = false;
            _coyoteUsable = true;
            _bufferedJumpUsable = true;
            _endedJumpEarly = false;
            GroundedChanged?.Invoke(true, Mathf.Abs(_frameVelocity.y));
        }
        // Left the Ground
        else if (_grounded && !groundHit)
        {
            _grounded = false;
            _frameLeftGrounded = _time;
            GroundedChanged?.Invoke(false, 0);
        }

        Physics2D.queriesStartInColliders = _cachedQueryStartInColliders;
    }


    private void HandleGravity()
    {
        if (_grounded && _frameVelocity.y <= 0f)
        {
            _frameVelocity.y = _stats.GroundingForce;
        }
        else if (isDashing == false)
        {
            {
                var inAirGravity = _stats.FallAcceleration;
                if (hasCastFireball)
                {
                    inAirGravity = _stats.FallAcceleration;
                }
                else if (_endedJumpEarly && _frameVelocity.y > 0) inAirGravity *= _stats.JumpEndEarlyGravityModifier;
                
                    _frameVelocity.y = Mathf.MoveTowards(_frameVelocity.y, -_stats.MaxFallSpeed, inAirGravity * Time.fixedDeltaTime);
            }
        }
        else { _rb.gravityScale = 0; }
    }

    private void ApplyMovement() => _rb.linearVelocity = _frameVelocity;






    public void OnMove(InputValue value)
    {
  
        _moveInput = value.Get<Vector2>();
    }

    public void OnDash(InputValue value)
    {
        
        if (value.isPressed && canDash && _moveInput.x != 0 && dashWait < 0 && !_attacking)
        {
            StartCoroutine(Dash());
        }
    }
    public void OnPause(InputValue value)
    {
        

        if (value.isPressed)
        {
            main.SetActive(true);
            Time.timeScale = 0;
        }
        
    }

public void ControllerIssues()
    {
        if (_controllerDown3 && v <= -.6 && _controllerUp == true)
        {
            _controllerDown2 = true;
            Debug.Log("2");


        }
        else if (v <= -.5)
        {
            _controllerDown = true;
            _controllerDown3 = true;
            Debug.Log("1");
        }
        else
        {
            _controllerDown = false;
        }

        if (v >= -.5)
        {
            _controllerUp = true;
        }

        else
        {
            _controllerUp = false;
        }

        
    }

    public void OnDrop(InputValue value)
    {
        
        
        if (_attacking) { return; }
        if (scheme == "Gamepad")
        {

            if (Gamepad.current.leftStick.value != Vector2.zero)
            {
                return;
            }
        }
        else if (value.isPressed && (isOnPlatform || isNearPlatform) && doublePress > 0)
        {
            StartCoroutine(Drop());
        }
        else if (value.isPressed && (isOnPlatform || isNearPlatform))
        {
            doublePress = 0.3f;

        }


    }

    public void OnControllerDrop(InputValue value)
    {
        var gamepad = Gamepad.current;
        if (_attacking) { return; }

        if (doublePressc < 0)
        {
            _controllerDown = false;
            _controllerDown2 = false;
        }

        if (value.isPressed && (isOnPlatform || isNearPlatform) && doublePressc > 0 && _controllerDown2 == true)
        {
            StartCoroutine(Drop());

        }
        else if (value.isPressed && (isOnPlatform || isNearPlatform) && v <= -.5)
        {
            doublePressc = 0.3f;

        }
    }



    private void AttackCheck()
    {
        if (_attacking)
        {
            if (_grounded)
            {
                if (attackMovementBuffer < 0)
                {
                    _frameVelocity.x = 0;
                }
            }
            if (_AnMchecker.AnimationEnd == true)
            {
                _attacking = false;
                _animator.SetBool("isAttackingDown", false);
                _animator.SetBool("isAttacking", false);
                _animator.SetBool("isAttackingUp", false);
                _animator.SetBool("isAirAttacking", false) ;
                _animator.SetBool("isAirAttackingUp", false);
                _animator.SetBool("isAirAttackingDown", false);
                _animator.SetBool("isSpecial", false);

            }
        }
        else  _attacking = false;
    }



    private IEnumerator Drop()
    {
        dropping = true;
        DisableCollisions();
        
        yield return new WaitForSeconds(platformTime);
        dropping = false;
        EnableCollisions();
    }


    public void OnAttack(InputValue value)
    {
        if ((_animator.GetBool("isAttackingDown") == false && (_animator.GetBool("isAttacking") == false && (_animator.GetBool("isAttackingUp") == false))) && !isDashing && value.isPressed)
        {
            _attacking = true;
            if (isDashingClock > 0)
            {
                attackMovementBuffer = .1f;
            }
            else attackMovementBuffer = .04f;
            _AnMchecker.AnimationStart = true;
            _AnMchecker.AnimationEnd = false;
        }
    }
    public void OnHoldDownV2(InputValue value)
    {
        if (value.isPressed)
        {
            _holdDown = true;
        }
        else
        {
            _holdDown = false;

        }
    }
    public void OnHoldUp(InputValue value)
    {
        if (value.isPressed)
        {
            _holdUp = true;
        }
        else 
        {
            _holdUp = false;
        }
    }
    private bool isGrowingFireball;
    public void OnSpecial(InputValue value)
    {
        Debug.Log(value.isPressed);
        PlayerController opponent = FindAnyObjectByType<PlayerController>();

        if (opponent.HitStun > 0 && KBCounter<0)
        {
            Debug.Log("CancelCode");
            _animator.SetBool("isRunning", false);
            _animator.SetBool("isAirAttacking", false);
            _animator.SetBool("isAttacking", false);
            _animator.SetBool("isAttackingUp", false);
            _animator.SetBool("isAttackingDown", false);
            _animator.SetBool("isAirAttackingUp", false);
            _animator.SetBool("isAirAttackingDown", false);
            _animator.SetBool("isSpecial", true);
            _special = true;
            
        }
        

        if (value.isPressed && ((_animator.GetBool("isAttackingDown") == false && (_animator.GetBool("isAttacking") == false && (_animator.GetBool("isAttackingUp") == false))) && (_animator.GetBool("isAirAttackingUp") == false) && (_animator.GetBool("isAirAttackingDown") == false) && (_animator.GetBool("isAirAttacking") == false) && !_attacking) && !isDashing && KBCounter < 0)
        {
            _animator.SetBool("isSpecial", true);
            pressingSpecial = true;

        }
        else pressingSpecial = false;

        if ((_animator.GetBool("isAttackingDown") == false && (_animator.GetBool("isAttacking") == false && (_animator.GetBool("isAttackingUp") == false))) && (_animator.GetBool("isAirAttackingUp") == false) && (_animator.GetBool("isAirAttackingDown") == false) && (_animator.GetBool("isAirAttacking") == false) && !isDashing && value.isPressed && KBCounter < 0)
        {
            _special = true;
            
            if (isDashingClock > 0)
            {
                attackMovementBuffer = .1f;
            }
            else attackMovementBuffer = .04f;
            _AnMchecker.AnimationStart = true;
            _AnMchecker.AnimationEnd = false;
        }
        else _special = false;
    }


    private void LaunchSmallFireball()
    {
        GameObject fb = Instantiate(fireBall, launchPoint.position,
            _playerDirection == -1 ? transform.rotation : transform.rotation * Quaternion.Euler(0, 180f, 0));

        fb.transform.localScale = Vector3.one * 1f;
        activeFireballs.Add(fb);


        var fireballRb = fb.GetComponent<Rigidbody2D>();
        if (fireballRb != null)
        {
            float speed = 20f;
            fireballRb.linearVelocity = new Vector2(_playerDirection * speed, 0);
        }

        var projCol = fb.GetComponent<Collider2D>();
        if (projCol != null && _col != null)
        {
            Physics2D.IgnoreCollision(projCol, _col, true);
            Physics2D.IgnoreCollision(projCol, hitStunBall, true);
        }
    }
    private void LaunchBigFireball()
    {
        PlayerController[] allPlayers = FindObjectsOfType<PlayerController>();
        PlayerController opponentController = null;
        foreach (var player in allPlayers)
        {
            if (player != this) // Exclude self
            {
                opponentController = player;
                break;
            }
        }

        Vector2 aimDirection;

        if (opponentController != null && opponentController != this)
        {
            Vector3 opponentTorso = opponentController.transform.position + Vector3.up * 2.0f; // Raise target 0.5 units
            aimDirection = (opponentTorso - launchPoint.position).normalized;

        }
        else
        {
            aimDirection = Vector2.right * _playerDirection; // Fallback
        }

        // Spawn and AIM
        GameObject fb = Instantiate(fireBall, launchPoint.position, Quaternion.identity);
        fb.transform.localScale = Vector3.one * 2f;

        // ROTATE TO AIM DIRECTION
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        fb.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        activeFireballs.Add(fb);

        // Ignore shooter collision
        Collider2D projCol = fb.GetComponent<Collider2D>();
        if (projCol != null)
        {
            Physics2D.IgnoreCollision(projCol, _col, true);
            Physics2D.IgnoreCollision(projCol, hitStunBall, true);
        }

    }


    private bool CanFireSpecial()
    {
        return !_animator.GetBool("isAttackingDown") &&
               !_animator.GetBool("isAttacking") &&
               !_animator.GetBool("isAttackingUp") &&
               !isDashing &&
               visibleFireballs < maxFireballs &&
               !isGrowingFireball;
    }



    public void OnJump(InputValue value)
    {
        if (_attacking) { 
            return; }

        _jumpToConsume = true;


        /*if (value.isPressed)
        {
            if (!_jumpToConsume && !HasBufferedJump) return;
            if (_grounded || CanUseCoyote) ExecuteJump();

            jumpBufferCounter = 0;
            
            _hasJumped = true;
            

        }
        else
        {
            
            _hasJumped = false;
            Debug.Log("Cat");

        }*/


        if (value.isPressed && jumpBufferTime < 0)
        {
            if (_grounded || CanUseCoyote) ExecuteJump();
            jumpBufferTime = .2f;


            jumpBufferCounter = 0;

            _hasJumped = true;
        }
        
        else { _hasJumped = false; }
    }

    private void AttackEnd()
    {
        if (_AnMchecker.AnimationEnd == true)
        {
            _attacking = false;
            
        }
    }

    private IEnumerator Dash()
    {
        Debug.Log("Dash check v3");
        canDash = false;
        isDashing = true;
        
        float originalGravity = _rb.gravityScale;
        _rb.gravityScale = 0;
        _trail.emitting = true;
        if (_playerDirection == 1 && _holdUp && _moveInput.x != 0)
        {
            float HorDash = HorizonalDashPower * -.5f;
            float VerDash = VerticalDashPower * .5f;
            _frameVelocity = new Vector2(HorDash, transform.localScale.y * VerDash);
        }
        else if (_playerDirection == 1 && (_holdDown) && _moveInput.x != 0)
        {
            float HorDash = HorizonalDashPower * -.8f;
            float VerDash = VerticalDashPower * -.8f;
            isDashingClock = .4f;
            _frameVelocity = new Vector2(HorDash, transform.localScale.y * VerDash);
        }
        else if (_playerDirection == 1 && _moveInput.x != 0)
        {
            float HorDash = HorizonalDashPower * -1;
            float VerDash = VerticalDashPower * 0;
            _frameVelocity = new Vector2(HorDash, transform.localScale.y * VerDash);
            dashWait = .2f;
        }
        else if (_playerDirection == -1 && _holdUp && _moveInput.x != 0)
        {
            float HorDash = HorizonalDashPower * .5f;
            float VerDash = VerticalDashPower * .5f;
            _frameVelocity = new Vector2(HorDash, transform.localScale.y * VerDash);
        }
        else if (_playerDirection == -1 && (_holdDown) && _moveInput.x != 0)
        {
            float HorDash = HorizonalDashPower * .8f;
            float VerDash = VerticalDashPower * -.8f;
            isDashingClock = .4f;
            _frameVelocity = new Vector2(HorDash, transform.localScale.y * VerDash);
        }
        else if (_playerDirection == -1 && _moveInput.x != 0)
        {
            float HorDash = HorizonalDashPower * 1;
            float VerDash = VerticalDashPower * 0;
            _frameVelocity = new Vector2(HorDash, transform.localScale.y * VerDash);
            dashWait = .2f;
        }

        if (_grounded == true)
        {

            isDashing = false;
            _rb.gravityScale = originalGravity;
            _trail.emitting = false;
            yield break;
        }
        yield return new WaitForSeconds(dashingTime);

        _rb.gravityScale = originalGravity;
        isDashing = false;
        _trail.emitting = false;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {


        if (collision.gameObject.CompareTag("Platform"))
        {
            isOnPlatform = true;
            _grounded = true;

        }
        if (collision.gameObject.tag == "nGround")
        {
            EnableCollisions();
        }

        if (collision.gameObject.tag == "TopWall")
        {
            _frameVelocity.y = Mathf.Min(0, _frameVelocity.y);
        }

    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            isOnPlatform = false;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {

        
        if (collision.gameObject.tag == "nPlatform")
        {
            if (!_grounded)
            {
                isNearPlatform = true;
            }

        }
        else
        {
            isNearPlatform = false;
        }

    }

    private void HandleJump()
    {



        if (!_endedJumpEarly && !_grounded && _rb.linearVelocity.y > 0 && !_hasJumped) _endedJumpEarly = true; 



        if (!_jumpToConsume && !HasBufferedJump) return;

        

        _jumpToConsume = false;



    }

    private void ExecuteJump()
    {
        _endedJumpEarly = false;
        _timeJumpWasPressed = 0;
        _bufferedJumpUsable = false;
        _coyoteUsable = false;
        _frameVelocity.y = _stats.JumpPower;
        _grounded = false;

    }
    #endregion
    // Animations and stuff
    #region
    private void ApplyAnimation()
    {


        if (KBCounter > 0)
        {
            _animator.SetBool("isRunning", false);
            _animator.SetBool("isAirAttacking", false);
            _animator.SetBool("isAttacking", false);
            _animator.SetBool("isAttackingUp", false);
            _animator.SetBool("isAttackingDown", false);
            _animator.SetBool("isAirAttackingUp", false);
            _animator.SetBool("isAirAttackingDown", false);
            _animator.SetBool("isInStun", true);
            _animator.SetBool("isSpecial", false);
            _attacking = false;
        }
        else if (_special == true && cancelNormal == true)
        {
            _animator.SetBool("isSpecial", true);

            AttackCheck();
        }
        else if (_attacking == true && _holdDown && !_grounded)
        {
            _animator.SetBool("isAirAttackingDown", true);

            AttackCheck();
        }
        else if (_attacking == true && _holdUp && !_grounded)
        {
            _animator.SetBool("isAirAttackingUp", true);

            AttackCheck();
        }
        else if ((_animator.GetBool("isAirAttacking") == true || _animator.GetBool("isAirAttackingUp") == true || _animator.GetBool("isAirAttackingDown") == true) && _grounded)
        {
            _animator.SetBool("isAirAttacking", false);
            _animator.SetBool("isAirAttackingUp", false);
            _animator.SetBool("isAirAttackingDown", false);
            _attacking = false;
            AttackCheck();
        }
        else if (_attacking == true && (_holdDown) == true && _grounded)
        {
            _animator.SetBool("isAttackingDown", true);


            groundDeceleration = 100;
            AttackCheck();
        }
        else if (_attacking == true && _holdUp && _grounded)
        {
            _animator.SetBool("isAttackingUp", true);


            groundDeceleration = 100;
            AttackCheck();
        }

        else if (_attacking == true && _grounded)
        {
            _animator.SetBool("isAttacking", true);


            AttackCheck();


        }

        else if (_attacking == true && !_grounded)
        {
            _animator.SetBool("isAirAttacking", true);
            _animator.SetBool("isAttacking", false);
            _animator.SetBool("isAttackingUp", false);
            _animator.SetBool("isAttackingDown", false);

            AttackCheck();


        }
        else if (_moveInput.x != 0 && !_attacking)
        {
            _animator.SetBool("isRunning", true);
            _animator.SetBool("isInStun", false);
        }
        else
        {
            _animator.SetBool("isRunning", false);
            _animator.SetBool("isInStun", false);
        }
        /*else if (_attacking == false)
        {
            
            _animator.SetBool("isAttackingDown",false);
            _animator.SetBool("isAttacking", false);
            _animator.SetBool("isAirAttacking", false);
            _animator.SetBool("isAttackingUp", false);
            _attacking = false;

        }*/
    }

    public bool IsFullyInsideTrigger(Collider2D triggerCollider)
    {
        Bounds playerBounds = hitStunBall.bounds;           
        Bounds triggerBounds = triggerCollider.bounds; 

        return triggerBounds.min.x <= playerBounds.min.x &&
               triggerBounds.min.y <= playerBounds.min.y &&
               triggerBounds.max.x >= playerBounds.max.x &&
               triggerBounds.max.y >= playerBounds.max.y;
    }
    #endregion
    // Knockback Working
    #region
    private void OnTriggerStay2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("nWall"))
        {
            if (IsFullyInsideTrigger(collision)) { 
                if (KBCounter > 0)
                {
                    Debug.Log("stay");
                    oldRbVel = _rb.linearVelocity;
                }
            }
            
        }
        if (collision.gameObject.tag == "TopWallBorder" && KBCounter > 0)
        {
            if (HitStun < 0)
            {
                
                _rb.linearVelocity = new Vector2(oldRbVel.x, oldRbVel.y * -.75f);
            }
            

        }

        if (collision.gameObject.tag == "nGround" && KBCounter > 0)
        {
            if (HitStun < 0)
            {
                
                _rb.linearVelocity = new Vector2(oldRbVel.x, oldRbVel.y * -.75f);
            }
            

        }
        if (collision.gameObject.tag == "SideWallBorder" && KBCounter > 0)
        {
            if (HitStun < 0)
            {
                if (KnockFromRight == true)
                {
                    
                    _rb.linearVelocity = new Vector2(oldRbVel.x * -.75f, oldRbVel.y);
                }
                else
                {
                    
                    _rb.linearVelocity = new Vector2(oldRbVel.x * -.75f, oldRbVel.y);
                }
            }
            

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("enter");
        /*if (collision.gameObject.tag == "nWall")
        {
            if (KBCounter > 0 && HitStun < 0)
            {
                oldRbVel = _rb.linearVelocity;
                
            }
        }*/
        if (collision.gameObject.tag == "HitBox")
        {
            kb = null;
            kb = collision.GetComponent<KnockbackHitboxCalc>();

            

            if (HitStun < 0)
            {


                Debug.Log("Hit");
                if (collision.transform.position.x <= transform.position.x)
                {
                    KnockFromRight = false;
                    KBCounter = kb.newKBCounter;
                    HitStun = kb.newHitStun;
                    KBForceH = kb.newKBForceH;
                    KBForceV = kb.newKBForceV;
                    OGhitStun = HitStun;
                    damageAmount = kb.newDamageAmount;
                    KBTotalTime = kb.newKBtotalTime;
                    Debug.Log("ShouldFly");
                    hit = true;



                    _rb.linearVelocity = new Vector2(0, 0);
                    TakeDamage(damageAmount);
                }

                else
                {
                    KnockFromRight = true;
                    KBCounter = kb.newKBCounter;
                    HitStun = kb.newHitStun;
                    KBForceH = kb.newKBForceH;
                    KBForceV = kb.newKBForceV;
                    OGhitStun = HitStun;
                    hit = true;
                    damageAmount = kb.newDamageAmount;
                    KBTotalTime = kb.newKBtotalTime;
                    _rb.linearVelocity = new Vector2(0, 0);
                    TakeDamage(damageAmount);
                }

            }

        }
        
        if (collision.gameObject.tag == "TopWallBorder" && KBCounter > 0)
        {
            HitStun = OGhitStun * .5f;
            

            TakeDamage(damageAmount / 2);

            if (_topWallColor.material.color == Color.yellow)
            {
                _topWallColor.material.color = Color.red;
                oldRbVel = new Vector2(0, 0);
                KBCounter = .01f;
            }

            else if (_rb.linearVelocity.y >= 0)
            {
                _topWallColor.material.SetColor("_Color", Color.yellow);
                TopWall.material = BrokenGlass;

            }

        }

        else if (collision.gameObject.tag == "nGround" && KBCounter > 0)
        {
            if (_bottomWallColor.material.color == Color.yellow)
            {
                _bottomWallColor.material.color = Color.red;
                oldRbVel = new Vector2(0, 0);
                KBCounter = .01f;
            }
            else
            {
                HitStun = OGhitStun * .5f;
               
                _bottomWallColor.material.SetColor("_Color", Color.yellow);
                BottomWall.material = BrokenGlass;

            }

            TakeDamage(damageAmount / 2);



        }
        else if (collision.gameObject.tag == "SideWallBorder" && KBCounter > 0)
        {
            HitStun = OGhitStun * .5f;
            
            TakeDamage(damageAmount / 2);

            if (oldRbVel.x < 0)
            {
                if (_leftWallColor.material.color == Color.yellow)
                {

                    _leftWallColor.material.color = Color.red;
                    oldRbVel = new Vector2(0, 0);
                    KBCounter = .01f;
                }
                else
                {
                    _leftWallColor.material.SetColor("_Color", Color.yellow);
                    LeftWall.material = BrokenGlass;
                    wall = true;
                }

                
            }
            else
            {
                if (_rightWallColor.material.color == Color.yellow)
                {

                    _rightWallColor.material.color = Color.red;
                    oldRbVel = new Vector2(0, 0);
                    KBCounter = .01f;

                }
                else
                {

                    _rightWallColor.material.SetColor("_Color", Color.yellow);
                    RightWall.material = BrokenGlass;
                    wall = true;
                }
            }

        }

    }
    void TakeDamage(int damage)
    {
        currrentHealth -= damage;

        HealthBar.SetHealth(currrentHealth);
    }
    
    private void KnockbackEntity()
    {
        if (KBCounter > 0 && HitStun < 0)
        {
            _rb.linearVelocity *= Mathf.Exp(-5 * Time.fixedDeltaTime);
        }
        if (!dropping && KBCounter < 0)
        {
            
            EnableCollisions();
        }
        if (KBCounter < 0)
        {
            _col.enabled = true;
            hitStunBall.enabled = false;
        }
        else
        {
            HitStun -= Time.deltaTime;
            _col.enabled = false;
            hitStunBall.enabled = true;
            DisableCollisions();
            if (HitStun > 0)
            {
                _rb.linearVelocity = new Vector2(0, 0);
            }
            else if (KBCounter > 0 && KnockFromRight == true && hit == true && HitStun < 0)
            {
                
                _rb.linearVelocity = new Vector2(KBForceH * -1, KBForceV);
                hit = false;
            }
            else if (KBCounter > 0 && hit == true && HitStun < 0)
            {
                //_rb.linearVelocity = new Vector2(0, 0);
                _rb.linearVelocity = new Vector2(KBForceH, KBForceV);
                hit = false;
            }
            else if (HitStun > 0 && wall)
            {


            }
            else if (wall)
            {

                wall = false;
            }
            
            else
            {


            }
        }
    }
    private void BackupKnockbackOffWall()
    {
        if (oldRbVel.x < 5 && oldRbVel.y < 5 && oldRbVel.x > -5 && oldRbVel.y > -5 && KBTotalTime < .2)
        {
            if (gameObject.transform.position.x > 0)
            {
                oldRbVel = new Vector2(KBForceH * .78f, KBForceV * .78f);
            }
            else
            {
                oldRbVel = new Vector2(KBForceH * -.78f, KBForceV * .78f);
            }
        }
    }
    private void ColorChanging()
    {

        if (HitStun > 0)
        {
           
        }
        else if (KBCounter < 0)
        {
            
            _topWallColor = GameObject.Find("_topWall").GetComponent<Renderer>();
            
            _bottomWallColor = GameObject.Find("_bottomWall").GetComponent<Renderer>();
            ;
            _leftWallColor = GameObject.Find("_leftWall").GetComponent<Renderer>();
            
            _rightWallColor = GameObject.Find("_rightWall").GetComponent<Renderer>();
            
        }
        else
        {
            
        }
    }
    #endregion
}
