using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalWaves = 3;
    public int currentWave = 0;
    public bool WaveActive = false;

    bool gameOver = false;

    UIManager ui;
    EnemySpawner spawner;
    Core core;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ui = FindFirstObjectByType<UIManager>();
        spawner = FindFirstObjectByType<EnemySpawner>();
        core = FindFirstObjectByType<Core>();
        ShowUpgradePhase();
    }

    void ShowUpgradePhase()
    {
        WaveActive = false;
        if (ui != null) ui.ShowUpgradePanel(true);
        OnCoreChanged();
        OnEnergyChanged();
        OnWaveChanged();
    }

    public void StartNextWave()
    {
        if (gameOver) return;
        if (WaveActive) return;
        currentWave++;
        WaveActive = true;
        if (ui != null) ui.ShowUpgradePanel(false);
        OnWaveChanged();
        if (spawner != null) spawner.StartWave(currentWave);
    }

    public void OnWaveCleared()
    {
        if (gameOver) return;
        WaveActive = false;
        if (currentWave >= totalWaves)
        {
            Win();
            return;
        }
        ShowUpgradePhase();
    }

    public void Win()
    {
        gameOver = true;
        WaveActive = false;
        if (ui != null) ui.ShowWin();
    }

    public void Lose()
    {
        if (gameOver) return;
        gameOver = true;
        WaveActive = false;
        if (ui != null) ui.ShowLose();
    }

    public void OnCoreChanged()
    {
        if (ui != null && core != null) ui.SetCore(core.hp, core.maxHp);
    }

    public void OnEnergyChanged()
    {
        if (ui != null && ResourceManager.Instance != null) ui.SetEnergy(ResourceManager.Instance.energy);
    }

    public void OnWaveChanged()
    {
        if (ui != null) ui.SetWave(currentWave, totalWaves);
    }

    public void Restart()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }
}
