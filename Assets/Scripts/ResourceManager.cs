using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance;
    public int energy = 20;

    void Awake()
    {
        Instance = this;
    }

    public void AddEnergy(int amount)
    {
        energy += amount;
        if (GameManager.Instance != null) GameManager.Instance.OnEnergyChanged();
    }

    public bool SpendEnergy(int amount)
    {
        if (energy < amount) return false;
        energy -= amount;
        if (GameManager.Instance != null) GameManager.Instance.OnEnergyChanged();
        return true;
    }
}
