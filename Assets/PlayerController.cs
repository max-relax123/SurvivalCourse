using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 14f;

    private Rigidbody2D rb;
    private float horizontalInput;
    private Vector3 initialScale;

    private bool isGrounded;
    private bool isTouchingLeftWall;
    private bool isTouchingRightWall;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        initialScale = transform.localScale;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        horizontalInput = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            horizontalInput -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            horizontalInput += 1f;

        FlipCharacter();

        if ((Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

        if ((Keyboard.current.spaceKey.wasReleasedThisFrame || Keyboard.current.wKey.wasReleasedThisFrame || Keyboard.current.upArrowKey.wasReleasedThisFrame) && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }
    }

    private void FixedUpdate()
    {
        float targetVelocityX = horizontalInput * moveSpeed;

        // Prevent pushing into walls while airborne so the character slides down smoothly
        if (!isGrounded)
        {
            if (isTouchingLeftWall && horizontalInput < 0f) targetVelocityX = 0f;
            if (isTouchingRightWall && horizontalInput > 0f) targetVelocityX = 0f;
        }

        rb.linearVelocity = new Vector2(targetVelocityX, rb.linearVelocity.y);

        // Reset flags at the end of the physics step; OnCollisionStay2D will re-enable them if still touching
        isGrounded = false;
        isTouchingLeftWall = false;
        isTouchingRightWall = false;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal;

            // Surface pushes up -> Ground
            if (normal.y > 0.7f)
            {
                isGrounded = true;
            }
            // Surface pushes right -> Wall is on the player's left
            else if (normal.x > 0.7f)
            {
                isTouchingLeftWall = true;
            }
            // Surface pushes left -> Wall is on the player's right
            else if (normal.x < -0.7f)
            {
                isTouchingRightWall = true;
            }
        }
    }

    private void FlipCharacter()
    {
        if (horizontalInput > 0f)
        {
            transform.localScale = new Vector3(Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
        }
        else if (horizontalInput < 0f)
        {
            transform.localScale = new Vector3(-Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
        }
    }
}
