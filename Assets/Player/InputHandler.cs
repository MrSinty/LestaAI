using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CameraController cameraController;
    private PlayerInputActions input;
    // private InputAction moveAction, lookAction, jumpAction;

    void Awake()
    {
        input = new PlayerInputActions();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    void Start()
    {
        // moveAction = InputSystem.actions.FindAction("Move");
        // lookAction = InputSystem.actions.FindAction("Look");
        // jumpAction = InputSystem.actions.FindAction("Jump");

        input.Player.Jump.performed += OnJumpPerformed;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Vector2 movementVector = input.Player.Move.ReadValue<Vector2>();
        playerController.Move(movementVector);

        Vector2 lookVector = input.Player.Look.ReadValue<Vector2>();
        // playerController.Rotate(lookVector);
        cameraController.RotateCamera(lookVector);
    }

    void OnJumpPerformed(InputAction.CallbackContext context)
    {
        playerController.Jump();
    }
}
