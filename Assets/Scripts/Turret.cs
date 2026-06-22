using UnityEngine;

public class Turret : MonoBehaviour
{
    public Projectile projectilePrefab;
    public int damage = 1;
    public float fireRate = 1.6f;
    public float range = 100f;

    float cooldown = 0f;

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.WaveActive) return;
        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;
        Enemy target = FindNearestEnemy();
        if (target == null) return;
        Shoot(target);
        cooldown = 1f / fireRate;
    }

    Enemy FindNearestEnemy()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        Enemy nearest = null;
        float best = range;
        foreach (Enemy e in enemies)
        {
            float d = Vector3.Distance(transform.position, e.transform.position);
            if (d < best)
            {
                best = d;
                nearest = e;
            }
        }
        return nearest;
    }

    void Shoot(Enemy target)
    {
        if (projectilePrefab == null) return;
        Projectile p = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        p.damage = damage;
        p.SetTarget(target.transform);
    }
}
