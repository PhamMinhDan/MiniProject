using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 6f;

    private CharacterController controller;
    private InputAction moveAction;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        // Tạo InputAction với composite 2D Vector (WASD)
        moveAction = new InputAction("Move", InputActionType.Value);

        // Composite 2D Vector (Digital Normalized - tốc độ ổn định khi chéo)
        moveAction.AddCompositeBinding("2DVector(mode=2)") // mode=2: Digital Normalized
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 move = new Vector3(input.x, 0f, input.y).normalized;

        controller.Move(move * speed * Time.deltaTime);
    }
}