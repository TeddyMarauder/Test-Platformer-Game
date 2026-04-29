using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject deathPanel;
    public GameObject winPanel;
    [Header("Coin info")]
    public TMP_Text coinInfo;
    [Header("HealthInfo")]
    public TMP_Text healthInfo;
    public TMP_Text maxHealthInfo;

    void Awake()
    {
        Instance = this;
        deathPanel.SetActive(false);
        winPanel.SetActive(false);
    }
    void Start()
    {
        coinInfo.text = PlayerStats.Instance.coins.ToString();
    }

    public void UpdateCoins()
    {
        coinInfo.text = PlayerStats.Instance.coins.ToString();
    }
    public void UpdateHealth()
    {
        healthInfo.text = PlayerStats.Instance.health.ToString();
    }
    public void UpdateMaxHealth()
    {
        maxHealthInfo.text = PlayerStats.Instance.maxHealth.ToString();
    }
    public void ShowDeathPanel()
    {
        Time.timeScale = 0.0f;
        deathPanel.SetActive(true);
    }
    public void ShowWinPanel()
    {
        Time.timeScale = 0.0f;
        winPanel.SetActive(true);
    }
}
