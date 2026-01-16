using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance;
    public GameObject powerUpSelectionPanel;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void ChoosePowerUp(int powerUpIndex)
    {
        Debug.Log("Power-up card clicked: " + powerUpIndex);

        if (powerUpSelectionPanel != null)
        {
            powerUpSelectionPanel.SetActive(false);
        }

        switch (powerUpIndex)
        {
            case 1:
                Debug.Log("Activating SPEED power-up");
                if (PlayerMovement.Instance != null)
                {
                    PlayerMovement.Instance.IncreaseSpeed(1.15f);
                }
                else
                {
                    Debug.LogWarning("PlayerMovement.Instance is null");
                }
                break;

            case 2:
                Debug.Log("Activating THROWING KNIFE power-up");
                if (ThrowingKnife.Instance != null)
                {
                    ThrowingKnife.Instance.Activate();
                }
                else
                {
                    Debug.LogWarning("ThrowingKnife.Instance is null");
                }
                break;

            case 3:
                Debug.Log("Activating BARRIER power-up");
                if (Barrier.Instance != null)
                {
                    Barrier.Instance.Activate();
                }
                else
                {
                    Debug.LogWarning("Barrier.Instance is null");
                }
                break;
        }

        if (GemManager.Instance != null)
        {
            GemManager.Instance.ClosePowerUpSelection();
        }
        else
        {
            Debug.LogWarning("GemManager.Instance is null");
        }
    }
}
