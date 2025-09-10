using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MoveBird : MonoBehaviour
{
    [Header("Levitation")]
    [SerializeField] private float levitateAmplitude = 0.3f;
    [SerializeField] private float levitateFrequency = 1.2f;
    private bool hasInput = false;
    private float levitateStartY;
    private float levitateTimer = 0f;

    [SerializeField] private float gravityScale = 3f;     // Gravity multiplier
    [SerializeField] private float jumpForce = 6f;        // Upward push on jump
    [SerializeField] private float maxUpSpeed = 7f;       // Max upward velocity
    [SerializeField] private float maxDownSpeed = -10f;   // Max downward velocity
    [SerializeField] private float rotationSpeed = 5f;    // Smooth tilt speed

    private Rigidbody2D rb;
    private GameManager gameManager;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gameManager = GameManager.I;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Only trigger GameOver if not already in GameOver
        if (gameManager.state == gameState.GameOver)
            return;
        // If hit ground, always game over
        if (collision.gameObject.CompareTag("Ground"))
        {
            gameManager.state = gameState.GameOver;
        }
        // If hit pipe, only game over if not already in GameOver
        else if (collision.gameObject.CompareTag("Pipe"))
        {
            gameManager.state = gameState.GameOver;
            // After this, ignore further pipe collisions so bird falls through
            Physics2D.IgnoreCollision(collision.collider, GetComponent<Collider2D>(), true);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Score"))
        {
            gameManager.SetScore(gameManager.Score + 1);
        }
        
    }

    void OnEnable()
    {
        // Reset state
        transform.position = Vector3.zero;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = gravityScale;

    hasInput = false;
    levitateStartY = transform.position.y;
    levitateTimer = 0f;
    }

    void Update()
    {
        if (gameManager.state == gameState.GameOver)
            return;
        // Check if game is in Waiting state (levitate mode)
        bool waiting = false;
        if (GameManager.I != null && GameManager.I.state == gameState.Waiting)
            waiting = true;

        // Detect first input
        if (!hasInput && Input.anyKeyDown && !Input.GetKeyDown(KeyCode.R))
        {
            hasInput = true;
            rb.gravityScale = gravityScale;
        }

        if (!hasInput && waiting)
        {
            // Levitate up and down
            levitateTimer += Time.deltaTime;
            float offset = Mathf.Sin(levitateTimer * levitateFrequency * Mathf.PI * 2f) * levitateAmplitude;
            transform.position = new Vector3(transform.position.x, levitateStartY + offset, transform.position.z);
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
        }
        else
        {
            // Normal controls
            if (Input.GetKeyDown(KeyCode.Space))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }

            // Clamp vertical speed
            float clampedY = Mathf.Clamp(rb.linearVelocity.y, maxDownSpeed, maxUpSpeed);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, clampedY);

            // Reset for testing
            if (Input.GetKeyDown(KeyCode.R))
            {
                transform.position = Vector3.zero;
                rb.linearVelocity = Vector2.zero;
                hasInput = false;
                levitateStartY = transform.position.y;
                levitateTimer = 0f;
            }
        }

        // Rotate bird
        OrientBird();
    }

    void OrientBird()
    {
        float vy = rb.linearVelocity.y;
        float targetAngle = 0f;
        if (vy > 0f)
        {
            // Going up: 0° (flat) to 30° (up)
            targetAngle = Mathf.Lerp(0f, 30f, vy / maxUpSpeed);
        }
        else if (vy < 0f)
        {
            // Going down: 0° (flat) to -90° (down)
            targetAngle = Mathf.Lerp(0f, -90f, vy / maxDownSpeed);
        }
        // Smooth rotation
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.Euler(0, 0, targetAngle),
            rotationSpeed * Time.deltaTime
        );
    }
}
