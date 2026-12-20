using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SonicPlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float boostSpeed = 15f;
    public float jumpHeight = 2.2f;
    public float gravity = -22f;
    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 verticalVelocity;
    private Vector2 mobileInput;
    private bool jumpRequested;
    private bool boostHeld;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        Vector2 input = mobileInput;
#if UNITY_EDITOR || UNITY_STANDALONE
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.GetButtonDown("Jump")) jumpRequested = true;
        boostHeld = Input.GetKey(KeyCode.LeftShift);
#endif
        Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
        forward.y = 0; right.y = 0;
        forward.Normalize(); right.Normalize();
        Vector3 move = forward * input.y + right * input.x;
        if (move.sqrMagnitude > 1f) move.Normalize();

        float speed = boostHeld ? boostSpeed : moveSpeed;
        controller.Move(move * speed * Time.deltaTime);

        if (move.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 12f * Time.deltaTime);

        if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
        if (jumpRequested && controller.isGrounded)
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        jumpRequested = false;
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }

    public void SetMoveInput(Vector2 value) { mobileInput = Vector2.ClampMagnitude(value, 1f); }
    public void RequestJump() { jumpRequested = true; }
    public void SetBoost(bool value) { boostHeld = value; }
}
