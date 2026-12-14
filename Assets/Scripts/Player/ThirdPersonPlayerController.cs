using UnityEngine;

/// <summary>
/// Premier contrôleur de déplacement de K.O.
/// Ajouter un CharacterController au GameObject du joueur.
/// Une future interface tactile alimentera MoveInput, RunHeld et JumpRequested.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ThirdPersonPlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2.2f;
    [SerializeField] private float runSpeed = 4.5f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private float jumpHeight = 1.1f;
    [SerializeField] private float gravity = -20f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    public Vector2 MoveInput { get; set; }
    public bool RunHeld { get; set; }
    public bool JumpRequested { get; set; }

    private CharacterController characterController;
    private float verticalVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        ReadKeyboardFallback();
        MoveCharacter();
    }

    private void ReadKeyboardFallback()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        if (MoveInput.sqrMagnitude < 0.001f)
            MoveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (Input.GetKey(KeyCode.LeftShift))
            RunHeld = true;

        if (Input.GetButtonDown("Jump"))
            JumpRequested = true;
#endif
    }

    private void MoveCharacter()
    {
        Vector2 input = Vector2.ClampMagnitude(MoveInput, 1f);
        Vector3 forward = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
            : transform.forward;
        Vector3 right = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
            : transform.right;

        Vector3 direction = (forward * input.y + right * input.x).normalized;
        float speed = RunHeld ? runSpeed : walkSpeed;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                rotationSpeed * Time.deltaTime);
        }

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (JumpRequested && characterController.isGrounded)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = direction * speed;
        velocity.y = verticalVelocity;
        characterController.Move(velocity * Time.deltaTime);

        JumpRequested = false;
        RunHeld = false;
    }
}
