using UnityEngine;
using UnityEngine.InputSystem;

// Oyuncunun hareketi (4. hafta karşılığı, sade sürüm): Input System "Move" eylemi, WASD / ok tuşları / gamepad
[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;

    CharacterController body;
    InputAction move;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        move = new InputAction("Move", InputActionType.Value);
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        move.AddBinding("<Gamepad>/leftStick");
    }

    void OnEnable() => move.Enable();
    void OnDisable() => move.Disable();
    void OnDestroy() => move.Dispose();

    void Update()
    {
        Vector2 input = move.ReadValue<Vector2>();
        Vector3 dir = Vector3.ClampMagnitude(new Vector3(input.x, 0f, input.y), 1f);
        body.Move(dir * speed * Time.deltaTime);
        if (dir.sqrMagnitude > 0.01f) transform.forward = dir;
    }
}
