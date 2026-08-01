using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 7f;

    [SerializeField]
    private Transform groundCheck;

    [SerializeField]
    private float groundCheckDistance = 0.3f;

    [SerializeField]
    private float coyoteTime = 0.1f;

    [SerializeField]
    private float jumpBufferTime = 0.1f;

    private Rigidbody rb;
    private Vector3 movement;
    private bool isGrounded;
    private float coyoteTimeCounter;
    private float jumpBufferCounter;
    private GameManager gameManager;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        gameManager = FindAnyObjectByType<GameManager>();
    }

    void Update()
    {
        movement = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
        {
            movement.z += 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            movement.z -= 1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            movement.x += 1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            movement.x -= 1f;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (groundCheck != null)
        {
            Vector3 rayOrigin = groundCheck.position + Vector3.up * 0.1f;
            isGrounded = Physics.Raycast(
                rayOrigin,
                Vector3.down,
                groundCheckDistance
            );

            if (isGrounded)
            {
                coyoteTimeCounter = coyoteTime;
            }
            else
            {
                coyoteTimeCounter -= Time.deltaTime;
            }
        }

        if (
            jumpBufferCounter > 0f
            && coyoteTimeCounter > 0f
        )
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            coyoteTimeCounter = 0f;
            jumpBufferCounter = 0f;
        }

        if (transform.position.y < -5f)
        {
            gameManager.GameOver();
        }

        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        Vector3 newPosition = rb.position + movement * speed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }
}
