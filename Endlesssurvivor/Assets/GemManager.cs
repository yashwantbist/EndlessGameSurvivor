using UnityEngine;
using TMPro;

public class GemManager : MonoBehaviour
{
    public static GemManager Instance;

    [Header("UI")]
    public TextMeshProUGUI gemText;
    public GameObject powerUpSelectionPanel;
    public TextMeshProUGUI levelUpText;

    [Header("Settings")]
    public int totalGems = 0;
    private int gemsForLevelUp = 10;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (powerUpSelectionPanel != null)
            powerUpSelectionPanel.SetActive(false);

        if (levelUpText != null)
            levelUpText.text = ""; // Make sure it starts empty

        UpdateGemUI();
    }

    public void CollectGem(int value)
    {
        totalGems += value;
        UpdateGemUI();

        if (totalGems >= gemsForLevelUp)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        totalGems -= gemsForLevelUp;
        UpdateGemUI();

        if (levelUpText != null)
            levelUpText.text = "Level Up! Choose a Power-Up!";

        if (powerUpSelectionPanel != null)
        {
            powerUpSelectionPanel.SetActive(true);
            Time.timeScale = 0f; // Pause game
        }
    }

    public void ClosePowerUpSelection()
    {
        if (powerUpSelectionPanel != null)
            powerUpSelectionPanel.SetActive(false);

        if (levelUpText != null)
            levelUpText.text = "";

        Time.timeScale = 1f; // Resume game
    }
    private void UpdateGemUI()
    {
        if (gemText != null)
        {
            gemText.text = "Gems: " + totalGems;
        }
    }

}
