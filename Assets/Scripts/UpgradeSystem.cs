using UnityEngine;

public class UpgradeSystem : MonoBehaviour
{
    public static UpgradeSystem Instance;

    public int damageLevel = 0;
    public int fireRateLevel = 0;
    public int hpLevel = 0;

    void Awake()
    {
        Instance = this;
    }

    public int DamageCost()
    {
        return 20 + damageLevel * 15;
    }

    public int FireRateCost()
    {
        return 25 + fireRateLevel * 15;
    }

    public int HpCost()
    {
        return 15 + hpLevel * 10;
    }

    public bool BuyDamage()
    {
        if (ResourceManager.Instance == null) return false;
        if (!ResourceManager.Instance.SpendEnergy(DamageCost())) return false;
        damageLevel++;
        Turret t = FindFirstObjectByType<Turret>();
        if (t != null) t.damage += 1;
        return true;
    }

    public bool BuyFireRate()
    {
        if (ResourceManager.Instance == null) return false;
        if (!ResourceManager.Instance.SpendEnergy(FireRateCost())) return false;
        fireRateLevel++;
        Turret t = FindFirstObjectByType<Turret>();
        if (t != null) t.fireRate += 0.5f;
        return true;
    }

    public bool BuyHp()
    {
        if (ResourceManager.Instance == null) return false;
        if (!ResourceManager.Instance.SpendEnergy(HpCost())) return false;
        hpLevel++;
        Core c = FindFirstObjectByType<Core>();
        if (c != null) c.AddMaxHp(10);
        return true;
    }
}
