using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public int hp = 4;
    public int reward = 6;
    public int coreDamage = 5;

    bool dead = false;
    Transform target;

    void Start()
    {
        Core core = FindFirstObjectByType<Core>();
        if (core != null) target = core.transform;
    }

    void Update()
    {
        if (target == null) return;
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;
        hp -= amount;
        if (hp <= 0) Die();
    }

    void Die()
    {
        if (dead) return;
        dead = true;
        if (ResourceManager.Instance != null) ResourceManager.Instance.AddEnergy(reward);
        if (EnemySpawner.Instance != null) EnemySpawner.Instance.OnEnemyRemoved();
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (dead) return;
        Core core = other.GetComponent<Core>();
        if (core != null)
        {
            dead = true;
            core.TakeDamage(coreDamage);
            if (EnemySpawner.Instance != null) EnemySpawner.Instance.OnEnemyRemoved();
            Destroy(gameObject);
        }
    }
}
