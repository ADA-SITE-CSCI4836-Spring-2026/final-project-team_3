using UnityEngine;

public class BossEnemy : MonoBehaviour
{
    [Header("Stats")]
    public float baseSpeed = 4f;
    public float baseHealth = 20f;
    public int attackDamage = 1;
    public float attackRange = 3f;
    public float attackCooldown = 2f;
    public float circleRadius = 5f;

    [Header("Flight")]
    public float flyHeight = 10f;
    public float hoverVariance = 2f;
    public float diveRange = 6f; // dives when crystals are cleared

    private float currentHealth;
    private float maxHealth;
    private float moveSpeed;
    private float attackTimer;
    private Transform player;
    private Vector3 targetPosition;
    private Vector3 arenaCenter;


    void Start()
    {
        arenaCenter = Vector3.zero;
        int loop = GameManager.Instance.currentLoop;
        maxHealth = baseHealth * loop;
        currentHealth = maxHealth;
        moveSpeed = baseSpeed + (loop * 0.5f);
        attackDamage = 1 + (loop - 1);

        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.crystalsCleared)
            DiveBehavior();
        else
            CircleBehavior();

        attackTimer -= Time.deltaTime;
        if (Vector3.Distance(transform.position, player.position) <= attackRange
            && attackTimer <= 0f)
        {
            player.GetComponent<PlayerController>().TakeDamage(attackDamage);
            attackTimer = attackCooldown;
        }

        // Always face player
        Vector3 lookDir = player.position - transform.position;
        lookDir.y = 0;
        if (lookDir != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(lookDir), Time.deltaTime * 3f);
    }

    // Circles above arena while crystals are alive
    void CircleBehavior()
    {
        float angle = Time.time * 0.5f;
        // float radius = 12f;
        float radius = circleRadius;

        targetPosition = arenaCenter + new Vector3(
            Mathf.Sin(angle) * radius,
            flyHeight + Mathf.Sin(Time.time) * hoverVariance,
            Mathf.Cos(angle) * radius
        );
        transform.position = Vector3.MoveTowards(transform.position, targetPosition,
            moveSpeed * Time.deltaTime);
    }

    // Dives at player when all crystals are destroyed
    void DiveBehavior()
    {
        Vector3 diveTarget = player.position + Vector3.up * 1.5f;
        transform.position = Vector3.MoveTowards(transform.position, diveTarget,
            (moveSpeed * 1.5f) * Time.deltaTime);
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (!GameManager.Instance.crystalsCleared)
        {
            Debug.Log("Destroy all crystals first!");
            return; // immune while crystals are alive
        }
        currentHealth -= amount;
        Debug.Log($"Boss HP: {currentHealth}");
        if (currentHealth <= 0)
            GameManager.Instance.OnBossDefeated();
    }
}