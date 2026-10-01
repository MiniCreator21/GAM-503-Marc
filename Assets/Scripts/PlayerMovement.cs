using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    InputSystem_Actions controls;
    private Vector2 moveInput;

    [SerializeField] private float moveSpeed = 5f;

    [SerializeField] private GameObject trailPrefab;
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
    }

    private void DropTrail()
    {
        trailManager.AddPlayerTrail(Instantiate(trailPrefab, transform.position, Quaternion.identity).transform);
    }

    void OnDestroy()
    {
        controls.Player.Move.performed -= ctx => DropTrail();
        controls.Player.Move.canceled -= ctx => DropTrail();
        controls.Dispose();
    }
}
