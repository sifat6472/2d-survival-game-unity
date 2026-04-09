using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the player character's movement, attack, health, and animations.
/// </summary>
public class Player : MonoBehaviour
{
    // Health
    public int maxHealth = 3;                // Maximum health of the player
    public Text health;                      // UI Text element to show current health

    // Components
    public Animator animator;                // Animator for controlling animations
    public Rigidbody2D rb;                   // Rigidbody2D for physics-based movement

    // Jumping
    public float jumpHeight = 5f;            // Jump force
    public bool isGround = true;             // Is the player currently on the ground?

    // Movement
    private float movement;                  // Horizontal movement input
    public float moveSpeed = 5f;             // Movement speed
    private bool facingRight = true;         // Direction the player is currently facing

    // Attacking
    public Transform attackPoint;            // Empty object defining attack position
    public float attackRadius = 1f;          // Radius of attack range
    public LayerMask attackLayer;            // Layer of enemy objects

    // Called before the first frame update
    void Start()
    {
        // Initialization can be done here if needed
    }

    // Called once per frame
    void Update()
    {
        // Check for death
        if (maxHealth <= 0)
        {
            Die();
        }

        // Update health UI text
        health.text = maxHealth.ToString();

        // Get horizontal input (A/D or Left/Right arrows)
        movement = Input.GetAxis("Horizontal");

        // Flip character direction based on movement
        if (movement < 0f && facingRight)
        {
            transform.eulerAngles = new Vector3(0f, -180f, 0f);
            facingRight = false;
        }
        else if (movement > 0f && !facingRight)
        {
            transform.eulerAngles = new Vector3(0f, 0f, 0f);
            facingRight = true;
        }

        // Jump when Space is pressed
        if (Input.GetKey(KeyCode.Space) && isGround)
        {
            jump();
            isGround = false;
            animator.SetBool("Jump", true);
        }

        // Backward jump when Backspace is pressed
        if (Input.GetKeyDown(KeyCode.Backspace) && isGround)
        {
            JumpBackward();
            isGround = false;
            animator.SetBool("Jump", true);
        }

        // Set Run animation
        if (Mathf.Abs(movement) > 0f)
        {
            animator.SetFloat("Run", 1f);
        }
        else if (movement < 0.1f)
        {
            animator.SetFloat("Run", 0f);
        }

        // Attack on left mouse button
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
        }
    }

    // Called every fixed framerate frame (best for physics)
    private void FixedUpdate()
    {
        // Apply movement
        transform.position += new Vector3(movement, 0f, 0f) * Time.fixedDeltaTime * moveSpeed;
    }

    /// <summary>
    /// Performs a normal forward jump.
    /// </summary>
    void jump()
    {
        rb.AddForce(new Vector2(2f, jumpHeight), ForceMode2D.Impulse);
    }

    /// <summary>
    /// Performs a backward jump (used when Backspace is pressed).
    /// </summary>
    void JumpBackward()
    {
        rb.AddForce(new Vector2(-2f, jumpHeight), ForceMode2D.Impulse);
    }

    /// <summary>
    /// Detects collision with ground to reset jump state.
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGround = true;
            animator.SetBool("Jump", false);
        }
    }

    /// <summary>
    /// Handles attacking enemies within the attack radius.
    /// </summary>
    public void Attack()
    {
        Collider2D collinfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, attackLayer);
        if (collinfo)
        {
            PatrolEnemy enemy = collinfo.gameObject.GetComponent<PatrolEnemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(2); // Damage value can be adjusted
            }
        }
    }

    /// <summary>
    /// Draws the attack radius in the Scene view when selected.
    /// </summary>
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

    /// <summary>
    /// Reduces player health when damage is taken.
    /// </summary>
    /// <param name="damage">Amount of damage to take</param>
    public void TakeDamage(int damage)
    {
        if (maxHealth <= 0) return;
        maxHealth -= damage;
    }

    /// <summary>
    /// Called when health reaches zero. Destroys player and ends the game.
    /// </summary>
    void Die()
    {
        FindObjectOfType<GameManager>().isGameActive = false;
        Debug.Log("💀 Player Died! Game Over.");
        Time.timeScale = 0f; // Freeze game
        Destroy(this.gameObject);
    }

}
