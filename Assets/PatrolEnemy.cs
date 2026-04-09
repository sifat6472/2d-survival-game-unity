using UnityEngine;

/// <summary>
/// Handles enemy patrol, chase, attack, and health logic.
/// Enemy can patrol between platforms, chase the player when in range, and attack when close enough.
/// </summary>
public class PatrolEnemy : MonoBehaviour
{
    // Movement
    public float moveSpeed = 2f; // Speed while patrolling
    public bool facingLeft = true; // Initial facing direction

    // Ground check
    public Transform checkPoint; // Position used to detect ground ahead
    public float distance = 1f; // How far to check downward for ground
    public LayerMask layerMask; // Layer considered as ground

    // Player detection and attack
    public bool inRange = false; // Is the player within attackRange
    public Transform player; // Reference to the player transform
    public float attackRange = 5f; // Max distance for chasing
    public float retrieveDistance = 2.5f; // Min distance before attacking
    public float chaseSpeed = 4f; // Speed when chasing the player

    // Animation and combat
    public Animator animator; // Enemy animator
    public Transform attackPoint; // Position used to detect attack hit
    public float attackRadius = 0.5f; // Radius of the attack circle
    public LayerMask attackLayer; // Layers considered as targets (e.g., player)

    // Health
    public int maxHealth = 3; // Enemy health

    public string enemyID; // Unique ID for each enemy (e.g., "Enemy1", "Enemy2")


    // Called before the first frame update
    void Start()
    {
        // Initialization if needed
    }

    // Called once per frame
    void Update()
    {
        // Stop acting if the game is no longer active
        if (FindObjectOfType<GameManager>().isGameActive == false)
        {
            return;
        }

        // Die if health reaches zero
        if (maxHealth <= 0)
        {
            Die();
        }

        // Check if the player is within detection range
        inRange = Vector2.Distance(transform.position, player.position) <= attackRange;

        // If player is in range, chase or attack
        if (inRange)
        {
            // Flip to face the player
            if (player.position.x > transform.position.x && facingLeft)
            {
                transform.eulerAngles = new Vector3(0, -180, 0); // Face right
                facingLeft = false;
            }
            else if (player.position.x < transform.position.x && !facingLeft)
            {
                transform.eulerAngles = new Vector3(0, 0, 0); // Face left
                facingLeft = true;
            }

            // If far from player, chase
            if (Vector2.Distance(transform.position, player.position) >= retrieveDistance)
            {
                animator.SetBool("Attack1", false);
                transform.position = Vector2.MoveTowards(transform.position, player.position, chaseSpeed * Time.deltaTime);
            }
            else // Close enough to attack
            {
                animator.SetBool("Attack1", true);
            }
        }
        else
        {
            // Regular patrol movement to the left
            transform.Translate(Vector2.left * Time.deltaTime * moveSpeed);

            // Raycast to check ground ahead
            RaycastHit2D hit = Physics2D.Raycast(checkPoint.position, Vector2.down, distance, layerMask);

            // If no ground ahead, flip direction
            if (!hit && facingLeft)
            {
                transform.eulerAngles = new Vector3(0, -180, 0); // Face right
                facingLeft = false;
            }
            else if (!hit && !facingLeft)
            {
                transform.eulerAngles = new Vector3(0, 0, 0); // Face left
                facingLeft = true;
            }
        }
    }

    /// <summary>
    /// Handles the attack logic. Damages the player if within attack radius.
    /// </summary>
    public void Attack()
    {
        Collider2D collinfo = Physics2D.OverlapCircle(attackPoint.position, attackRadius, attackLayer);
        if (collinfo)
        {
            Player target = collinfo.gameObject.GetComponent<Player>();
            if (target != null)
            {
                target.TakeDamage(1); // Deal 1 damage to the player
            }
        }
    }

    /// <summary>
    /// Enemy takes damage and reduces health.
    /// </summary>
    /// <param name="damage">Amount of damage received</param>
    public void TakeDamage(int damage)
    {
        if (maxHealth <= 0) return;
        maxHealth -= damage;
    }

    /// <summary>
    /// Draws debug visualizations in the editor.
    /// Shows raycast, detection radius, and attack zone.
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (checkPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(checkPoint.position, Vector2.down * distance); // Ground check
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange); // Detection range

        if (attackPoint != null)
        {
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius); // Attack area
        }
    }


    /// <summary>
    /// Destroys the enemy GameObject when dead.
    /// </summary>
    void Die()
    {
        // Save that this enemy is dead
        PlayerPrefs.SetInt("EnemyDead_" + enemyID, 1);
        Destroy(this.gameObject);
    }

}
