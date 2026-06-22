using UnityEngine;

public class Core : MonoBehaviour
{
    public int maxHp = 30;
    public int hp;

    void Awake()
    {
        hp = maxHp;
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp < 0) hp = 0;
        if (GameManager.Instance != null) GameManager.Instance.OnCoreChanged();
        if (hp <= 0 && GameManager.Instance != null) GameManager.Instance.Lose();
    }

    public void AddMaxHp(int amount)
    {
        maxHp += amount;
        hp = maxHp;
        if (GameManager.Instance != null) GameManager.Instance.OnCoreChanged();
    }
}
