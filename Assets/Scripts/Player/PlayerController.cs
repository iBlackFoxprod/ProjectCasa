using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;
    public Transform groundCheck;

    [Header("Movement")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpHeight = 1.5f;
    [Range(0f, 1f)] public float movementSmoothing = 0.08f;
    [Range(0f, 0.5f)] public float inputDeadzone = 0.05f;

    [Header("Gravity")]
    public float gravity = -9.81f;

    [Header("Ground Check")]
    public float groundDistance = 0.3f;
    public LayerMask groundMask;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private Vector3 currentMoveDirection;
    private Vector3 moveDirectionVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null)
        {
            Camera mainCamera = Camera.main;
            cameraTransform = mainCamera != null ? mainCamera.transform : transform;
        }

        if (groundCheck == null)
        {
            groundCheck = transform;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        GroundCheck();
        Move();
        Jump();
        ApplyGravity();
    }

    void GroundCheck()
    {
        if (groundCheck == null)
        {
            groundCheck = transform;
        }

        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundMask
        );

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }

    void Move()
{
    Vector2 input = new Vector2(
        Input.GetAxisRaw("Horizontal"),
        Input.GetAxisRaw("Vertical")
    );

    if (input.magnitude < inputDeadzone)
        input = Vector2.zero;

    Vector3 forward = cameraTransform.forward;
    Vector3 right = cameraTransform.right;

    forward.y = 0;
    right.y = 0;

    forward.Normalize();
    right.Normalize();

    Vector3 targetDirection =
        forward * input.y +
        right * input.x;

    targetDirection.Normalize();

    currentMoveDirection = Vector3.SmoothDamp(
        currentMoveDirection,
        targetDirection,
        ref moveDirectionVelocity,
        movementSmoothing
    );

    float speed =
        Input.GetKey(KeyCode.LeftShift)
        ? runSpeed
        : walkSpeed;

    controller.Move(currentMoveDirection * speed * Time.deltaTime);

    // Rotate only while moving
    if(currentMoveDirection.sqrMagnitude > 0.01f)
    {
        Quaternion targetRotation =
            Quaternion.LookRotation(currentMoveDirection);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            12f * Time.deltaTime
        );
    }
}

    void Jump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}