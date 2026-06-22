using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text hpText;
    public Text energyText;
    public Text waveText;

    public GameObject upgradePanel;
    public Button damageButton;
    public Button fireRateButton;
    public Button hpButton;
    public Button startButton;
    public Text damageLabel;
    public Text fireRateLabel;
    public Text hpLabel;

    public GameObject winPanel;
    public GameObject losePanel;

    void Start()
    {
        if (damageButton != null) damageButton.onClick.AddListener(BuyDamage);
        if (fireRateButton != null) fireRateButton.onClick.AddListener(BuyFireRate);
        if (hpButton != null) hpButton.onClick.AddListener(BuyHp);
        if (startButton != null) startButton.onClick.AddListener(StartWave);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    public void SetCore(int hp, int maxHp)
    {
        if (hpText != null) hpText.text = "Ядро: " + hp + " / " + maxHp;
    }

    public void SetEnergy(int energy)
    {
        if (energyText != null) energyText.text = "Енергія: " + energy;
        RefreshButtons();
    }

    public void SetWave(int current, int total)
    {
        int show = current < 1 ? 1 : current;
        if (waveText != null) waveText.text = "Хвиля: " + show + " / " + total;
    }

    public void ShowUpgradePanel(bool show)
    {
        if (upgradePanel != null) upgradePanel.SetActive(show);
        RefreshButtons();
    }

    void RefreshButtons()
    {
        UpgradeSystem u = UpgradeSystem.Instance;
        ResourceManager r = ResourceManager.Instance;
        if (u == null || r == null) return;

        if (damageLabel != null) damageLabel.text = "+Шкода турелі\n" + u.DamageCost() + " енергії";
        if (fireRateLabel != null) fireRateLabel.text = "+Скоростріл\n" + u.FireRateCost() + " енергії";
        if (hpLabel != null) hpLabel.text = "+HP Ядра (лік.)\n" + u.HpCost() + " енергії";

        if (damageButton != null) damageButton.interactable = r.energy >= u.DamageCost();
        if (fireRateButton != null) fireRateButton.interactable = r.energy >= u.FireRateCost();
        if (hpButton != null) hpButton.interactable = r.energy >= u.HpCost();
    }

    void BuyDamage()
    {
        if (UpgradeSystem.Instance != null) UpgradeSystem.Instance.BuyDamage();
        RefreshButtons();
    }

    void BuyFireRate()
    {
        if (UpgradeSystem.Instance != null) UpgradeSystem.Instance.BuyFireRate();
        RefreshButtons();
    }

    void BuyHp()
    {
        if (UpgradeSystem.Instance != null) UpgradeSystem.Instance.BuyHp();
        RefreshButtons();
    }

    void StartWave()
    {
        if (GameManager.Instance != null) GameManager.Instance.StartNextWave();
    }

    public void ShowWin()
    {
        if (upgradePanel != null) upgradePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(true);
    }

    public void ShowLose()
    {
        if (upgradePanel != null) upgradePanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(true);
    }

    public void Restart()
    {
        if (GameManager.Instance != null) GameManager.Instance.Restart();
    }
}
