using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerManager))]
[RequireComponent(typeof(PlayerStamina))]
public class PlayerMovement : MonoBehaviour
{
    #region Variables 
    InputSystem_Actions controls;
    private Vector2 moveInput;

    private float moveSpeed = 8f;
    private float jumpForce = 8f;
    private float jumpTime = 1f;
    private bool jumping = false;
    private float staminaForJump = 4f;
    [SerializeField] private LayerMask groundRayLayerMask;
    private bool airborne = false;

    private bool stopTrail = false;
    private bool startNewTrail = true;
    private float trailDropInterval = 0.1f;
    private bool stopTrailTimer = false;
    private float trailTimer = 0f;
    private Vector3 lastTrailPosition;

    private PlayerStamina playerStamina;
    private TrailManager trailManager;
    #endregion 

    #region Awake 
    void Awake()
    {
        controls = new InputSystem_Actions();
        controls.Player.Enable();
        controls.Player.Move.performed += ctx => DropTrail();
        controls.Player.Move.canceled += ctx => DropTrail();
        controls.Player.Jump.performed += ctx => Jump();
    }
    #endregion

    #region Start 
    void Start()
    {
        startNewTrail = true;
        trailManager = GameObject.FindGameObjectWithTag("TrailManager").GetComponent<TrailManager>();
        playerStamina = GetComponent<PlayerStamina>();
    }

    public void InitialiseMovement(float moveSpeedAmount, float jumpForceAmount, float jumpTimeAmount, float staminaForJumpAmount, float trailDropIntervalInput)
    {
        moveSpeed = moveSpeedAmount;
        jumpForce = jumpForceAmount;
        jumpTime = jumpTimeAmount;
        staminaForJump = staminaForJumpAmount;
        trailDropInterval = trailDropIntervalInput;
    }
    #endregion

    #region Update 
    void Update()
    {
        UpdateMoveInput(controls.Player.Move.ReadValue<Vector2>());
        Move(moveInput);
        TrailTimer();
        CheckForGround();
        if (jumping) PerformJump();
        CheckToRegenerateStamina();
    }
    #endregion

    #region Move + input
    private void UpdateMoveInput(Vector2 input)
    {
        if (input == moveInput) return;
        moveInput = input;
        DropTrail();
    }

    private void Move(Vector2 direction)
    {
        transform.Translate(moveSpeed * Time.deltaTime * new Vector3(direction.x, 0, direction.y));
        stopTrailTimer = false;
    }
    #endregion

    #region Jump 
    private void CheckForGround()
    {
        if (Physics.Raycast(transform.position - (Vector3.down * 0.5f), Vector3.down, 1f, groundRayLayerMask))
        {
            airborne = false;
            if (stopTrail) stopTrail = false;
        }
        else playerStamina.StopStaminaRegeneration();
    }
    private void PerformJump()
    {
        StopTrail();
        transform.Translate(jumpForce * Time.deltaTime * Vector3.up);
        airborne = true;
    }
    private void Jump()
    {
        if (playerStamina.stamina < staminaForJump) return;
        playerStamina.StopStaminaRegeneration();
        if (!airborne)
        {
            StartCoroutine(JumpTime());
            playerStamina.TakeStamina(staminaForJump);
        }
    }
    private IEnumerator JumpTime()
    {
        jumping = true;
        yield return new WaitForSeconds(jumpTime);
        jumping = false;
    }
    #endregion
    
    #region Movement Check 
    private void CheckToRegenerateStamina()
    {
        if (moveInput != Vector2.zero) playerStamina.StopStaminaRegeneration();
        else if (!airborne && !playerStamina.staminaRegenerating) playerStamina.StartStaminaRegeneration();
    }
    #endregion

    #region Trail 
    private void TrailTimer()
    {
        if (stopTrailTimer) return;
        trailTimer += Time.deltaTime;
        if (trailTimer >= trailDropInterval)
        {
            trailTimer = 0f;
            if ((Vector3)transform.position != lastTrailPosition)
            {
                DropTrail();
            }
            else stopTrailTimer = true;
        }
    }
    private void DropTrail()
    {
        if (stopTrail) return;
        if (startNewTrail)
        {
            trailManager.StartNewPlayerTrail();
            startNewTrail = false;
        }
        if (!gameObject) return;
        trailManager.AddPlayerTrail(transform.position, Vector3.down * 0.45f);
        trailTimer = 0f;
        lastTrailPosition = transform.position;
    }
    private void StopTrail()
    {
        stopTrail = true;
        startNewTrail = true;
    }
    #endregion

    #region OnDestroy 
    void OnDestroy()
    {
        controls.Player.Move.performed -= ctx => DropTrail();
        controls.Player.Move.canceled -= ctx => DropTrail();
        controls.Player.Jump.performed -= ctx => Jump();
        controls.Dispose();
    }
    #endregion
}
