using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance;

    public Enemy enemyPrefab;
    public float radius = 7.5f;
    public float spawnInterval = 0.7f;

    int alive = 0;
    bool spawning = false;

    void Awake()
    {
        Instance = this;
    }

    public void StartWave(int wave)
    {
        StartCoroutine(SpawnWave(wave));
    }

    IEnumerator SpawnWave(int wave)
    {
        spawning = true;

        int fast;
        int normal;
        int tank;

        if (wave == 1)
        {
            fast = 4;
            normal = 3;
            tank = 0;
        }
        else if (wave == 2)
        {
            fast = 5;
            normal = 5;
            tank = 1;
        }
        else
        {
            fast = 6;
            normal = 6;
            tank = 3;
        }

        int total = fast + normal + tank;
        alive = total;

        for (int i = 0; i < total; i++)
        {
            int kind;
            if (i < fast) kind = 0;
            else if (i < fast + normal) kind = 1;
            else kind = 2;

            SpawnOne(kind);
            yield return new WaitForSeconds(spawnInterval);
        }

        spawning = false;

        if (alive <= 0 && GameManager.Instance != null) GameManager.Instance.OnWaveCleared();
    }

    void SpawnOne(int kind)
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector3 pos = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
        Enemy e = Instantiate(enemyPrefab, pos, Quaternion.identity);
        SpriteRenderer sr = e.GetComponent<SpriteRenderer>();

        if (kind == 0)
        {
            e.speed = 3.5f;
            e.hp = 2;
            e.reward = 4;
            e.coreDamage = 5;
            e.transform.localScale = Vector3.one * 0.5f;
            if (sr != null) sr.color = new Color(1f, 0.5f, 0.5f);
        }
        else if (kind == 1)
        {
            e.speed = 2f;
            e.hp = 4;
            e.reward = 6;
            e.coreDamage = 8;
            e.transform.localScale = Vector3.one * 0.7f;
            if (sr != null) sr.color = new Color(1f, 0.2f, 0.2f);
        }
        else
        {
            e.speed = 1f;
            e.hp = 12;
            e.reward = 14;
            e.coreDamage = 14;
            e.transform.localScale = Vector3.one * 1.1f;
            if (sr != null) sr.color = new Color(0.6f, 0f, 0f);
        }
    }

    public void OnEnemyRemoved()
    {
        alive--;
        if (alive <= 0 && !spawning && GameManager.Instance != null) GameManager.Instance.OnWaveCleared();
    }
}
