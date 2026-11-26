using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    InputSystem_Actions controls;
    private Vector2 moveInput;

    [SerializeField] private float moveSpeed = 8f;

    private bool stopTrail = false;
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
    }

    void Start()
    {
        trailManager = GameObject.FindGameObjectWithTag("TrailManager").GetComponent<TrailManager>();
    }

    void Update()
    {
        UpdateMoveInput(controls.Player.Move.ReadValue<Vector2>());
        Move(moveInput);
        TrailTimer();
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
        if (!stopTrail)
        {
            trailManager.AddPlayerTrail(transform.position,Vector3.down * 0.45f);
            trailTimer = 0f;
            lastTrailPosition = transform.position;
        }
    }

    void OnDestroy()
    {
        controls.Player.Move.performed -= ctx => DropTrail();
        controls.Player.Move.canceled -= ctx => DropTrail();
        controls.Dispose();
    }
}
