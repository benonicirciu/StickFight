using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    public KeyCode leftKey;
    public KeyCode rightKey;
    public KeyCode jumpKey;

    public Transform groundCheck;
    public LayerMask groundLayer;
    private bool isGrounded;
    private Rigidbody2D rb;

    // --- NEW: Stun Timer ---
    private float stunTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 1. Check if Stunned
        if (stunTimer > 0)
        {
            stunTimer -= Time.deltaTime;
            return; // STOP HERE! Do not run the movement code below while stunned
        }

        // 2. Check Ground
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        // 3. Movement Inputs
        float horizontalMove = 0f;

        if (Input.GetKey(leftKey))
        {
            horizontalMove = -1f;
            transform.localScale = new Vector3(-1, 1, 1); // Flip Left
        }
        else if (Input.GetKey(rightKey))
        {
            horizontalMove = 1f;
            transform.localScale = new Vector3(1, 1, 1); // Flip Right
        }

        // 4. Apply Velocity
        rb.linearVelocity = new Vector2(horizontalMove * moveSpeed, rb.linearVelocity.y);

        // 5. Jump
        if (Input.GetKeyDown(jumpKey) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    // --- NEW: Function to apply knockback ---
public void GetKnockedBack(Vector2 force)
    {
        // SAFETY CHECK: If the Rigidbody is missing, try to find it again
        if (rb == null) 
        {
            rb = GetComponent<Rigidbody2D>();
        }

        // Only push if we successfully found the Rigidbody
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; // Stop moving first
            rb.AddForce(force, ForceMode2D.Impulse); // Then get pushed
        }
    }
}