using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    InputSystem_Actions controls;
    private Vector2 moveInput;

    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float jumpTime = 1f;
    private bool jumping = false;
    [SerializeField] private LayerMask groundRayLayerMask;
    private bool airborne = false;

    private bool stopTrail = false;
    private bool startNewTrail = true;
    [SerializeField] private float trailDropInterval = 0.1f;
    private bool stopTrailTimer = false;
    private float trailTimer = 0f;
    private Vector3 lastTrailPosition;

    TrailManager trailManager;

    void Awake()
    {
        controls = new InputSystem_Actions();
        controls.Player.Enable();
        controls.Player.Move.performed += ctx => DropTrail();
        controls.Player.Move.canceled += ctx => DropTrail();
        controls.Player.Jump.performed += ctx => Jump();
    }

    void Start()
    {
        startNewTrail = true;
        trailManager = GameObject.FindGameObjectWithTag("TrailManager").GetComponent<TrailManager>();
    }

    void Update()
    {
        UpdateMoveInput(controls.Player.Move.ReadValue<Vector2>());
        Move(moveInput);
        TrailTimer();
        CheckForGround();
        if (jumping) PerformJump();
    }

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

    private void CheckForGround()
    {
        if (Physics.Raycast(transform.position - (Vector3.down * 0.5f), Vector3.down, 1f, groundRayLayerMask))
        {
            airborne = false;
            if (stopTrail) stopTrail = false;
        }
    }
    private void PerformJump()
    {
        StopTrail();
        transform.Translate(jumpForce * Time.deltaTime * Vector3.up);
        airborne = true;
    }
    private void Jump()
    {
        if (!airborne) StartCoroutine(JumpTime());
    }
    private IEnumerator JumpTime()
    {
        jumping = true;
        yield return new WaitForSeconds(jumpTime);
        jumping = false;
    }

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

    private void StopTrail()
    {
        stopTrail = true;
        startNewTrail = true;
    }
    private void DropTrail()
    {
        if (stopTrail) return;
        if (startNewTrail)
        {
            trailManager.StartNewPlayerTrail();
            startNewTrail = false;
        }
        trailManager.AddPlayerTrail(transform.position, Vector3.down * 0.45f);
        trailTimer = 0f;
        lastTrailPosition = transform.position;
    }

    void OnDestroy()
    {
        controls.Player.Move.performed -= ctx => DropTrail();
        controls.Player.Move.canceled -= ctx => DropTrail();
        controls.Player.Jump.performed -= ctx => Jump();
        controls.Dispose();
    }
}
