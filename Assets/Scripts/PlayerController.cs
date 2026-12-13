using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 6f;
    [SerializeField] Vector2 areaHalfSize = new Vector2(9.5f, 9.5f);

    InputAction moveAction;
    bool canMove = true;

    void Start()
    {
        // Keyboard (WASD/arrows) and the on-screen joystick both feed this one action
        moveAction = InputSystem.actions.FindAction("Player/Move");
    }

    void Update()
    {
        if (!canMove) return;
        Move(moveAction.ReadValue<Vector2>(), Time.deltaTime);
    }

    public void Move(Vector2 input, float deltaTime)
    {
        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 pos = transform.position + new Vector3(input.x, 0f, input.y) * speed * deltaTime;

        // Keep the player inside the play area
        pos.x = Mathf.Clamp(pos.x, -areaHalfSize.x, areaHalfSize.x);
        pos.z = Mathf.Clamp(pos.z, -areaHalfSize.y, areaHalfSize.y);
        transform.position = pos;
    }

    public void SetCanMove(bool value)
    {
        canMove = value;
    }
}
