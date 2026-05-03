using UnityEngine;
using UnityEngine.AI;

public class BossEnemy : MonoBehaviour
{
    [Header("Stats")]
    public float baseHealth = 100f;
    public float baseSpeed = 4f;
    public int attackDamage = 1;
    public float attackRange = 2.5f;
    public float attackCooldown = 2f;

    [Header("Rage")]
    public float rageCooldownMin = 0.5f;
    public float rageSpeedMax = 10f;

    private float currentHealth;
    private float maxHealth;
    private float moveSpeed;
    private float attackTimer;
    private Transform player;
    private NavMeshAgent agent;

    float RageLevel => 1f - (currentHealth / maxHealth);

    void Start()
    {
        if (GameManager.Instance == null) return;

        int loop = GameManager.Instance.currentLoop;
        maxHealth = baseHealth * loop;
        currentHealth = maxHealth;
        moveSpeed = baseSpeed + (loop * 0.5f);
        attackDamage = 1 + (loop - 1);

        player = GameObject.FindWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;

        if (HUDManager.Instance != null)
            HUDManager.Instance.UpdateBossHealth(currentHealth, maxHealth);
    }

    void Update()
    {
        if (player == null) return;
        if (GameManager.Instance == null) return;
        if (agent == null) return;

        float currentSpeed = Mathf.Lerp(moveSpeed, rageSpeedMax, RageLevel);
        agent.speed = currentSpeed;
        agent.SetDestination(player.position);
        agent.stoppingDistance = attackRange;

        // Fix facing direction
        Vector3 direction = player.position - transform.position;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            targetRotation *= Quaternion.Euler(0, 185, 0); // ← add this line
            transform.rotation = Quaternion.Slerp(transform.rotation,
                targetRotation, Time.deltaTime * 5f);

        }
    }
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0f);

        if (HUDManager.Instance != null)
            HUDManager.Instance.UpdateBossHealth(currentHealth, maxHealth);

        if (currentHealth <= 0f)
            GameManager.Instance.OnBossDefeated();
    }
}