using UnityEngine;

public class Crystal : MonoBehaviour
{
    public float healAmount = 0.5f; // heals boss per second if alive
    private BossEnemy boss;

    void Start()
    {
        boss = FindObjectOfType<BossEnemy>();
    }

    void Update()
    {
        if (boss != null)
            boss.Heal(healAmount * Time.deltaTime);
    }

    public void Destroy()
    {
        GameManager.Instance.OnCrystalDestroyed();
        // Optional: explosion effect here
        Destroy(gameObject);
    }
}