using UnityEngine;

public class Trap : MonoBehaviour
{
    #region Falling Trap

    [Header("Trap Fall")]

    // Enables/disables the falling trap behaviour.
    [SerializeField] private bool canFall = false;

    // Maximum distance to check for the player.
    [SerializeField] private float playerCheckDistance = 3f;

    // Horizontal offset applied to the ray direction.
    [SerializeField] private float xOffsetEndPoint = 0f;

    // Falling speed in units per second.
    [SerializeField] private float fallSpeed = 1f;

    // Layer used to detect the player.
    [SerializeField] private LayerMask playerLayer;

    // Delay before destroying the trap after it hits the ground.
    [SerializeField] private float destroyDelay = 1f;

    // True after the player has been detected.
    private bool playerDetected = false;

    // True while the trap is falling.
    private bool isFalling = false;

    // Prevents scheduling Destroy() more than once.
    private bool destroyed = false;

    #endregion

    [Space]
    [Space]

    #region Spawn

    [Header("Spawn")]

    // Percentage chance that this trap will spawn.
    [SerializeField] protected float chanceToSpawn = 60f;

    protected virtual void Start()
    {
        bool canSpawn = chanceToSpawn > Random.Range(0, 100);

        if (!canSpawn)

    [SerializeField, Range(0, 100)]
    protected int chanceToSpawn = 60;

    protected virtual void Start()
    {
        // Decide whether this trap should appear when the level starts.
        if (Random.Range(0, 100) > chanceToSpawn)
        {
            Destroy(gameObject);
        }
    }

    #endregion


    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        // Damage the player.
        if (other.CompareTag("Player"))
            other.GetComponent<PlayerMovement>().Damage();

        // Destroy the trap after it lands.
        if (!destroyed && isFalling && other.CompareTag("Ground"))
        {
            destroyed = true;
            Destroy(gameObject, destroyDelay);
        }
    }


    #region Falling Trap

    private void Update()
    {
        if (!canFall)
            return;

        // Start falling once the player is detected.
        if (!playerDetected && IsPlayerDetected())
        {
            playerDetected = true;
            StartFalling();
        }


    }


    private void FixedUpdate()
    {
        // Move downward while falling.
        if (isFalling)
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }


    // Checks if the player is below the trap.
    private bool IsPlayerDetected()
    {
        Vector2 direction = (Vector2.down + Vector2.right * xOffsetEndPoint).normalized;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            direction,
            playerCheckDistance,
            playerLayer);

        return hit.collider != null;
    }


    // Starts the falling behaviour.
    private void StartFalling()
    {
        isFalling = true;
    }


    // Draw the detection ray in the Scene view.
    private void OnDrawGizmos()
    {
        if (!canFall)
            return;

        Gizmos.color = playerDetected ? Color.red : Color.green;

        Vector3 endPoint = transform.position +
                           ((Vector3.down + Vector3.right * xOffsetEndPoint).normalized * playerCheckDistance);

        Gizmos.DrawLine(transform.position, endPoint);
        Gizmos.DrawSphere(endPoint, 0.1f);
    }

    #endregion
}