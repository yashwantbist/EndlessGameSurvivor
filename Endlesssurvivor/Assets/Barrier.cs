using UnityEngine;

public class Barrier : MonoBehaviour
{
    public static Barrier Instance;
    public GameObject barrierPrefab;
    private GameObject activeBarrier;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void Activate()
    {
        if (activeBarrier == null)
        {
            activeBarrier = Instantiate(barrierPrefab, transform.position, Quaternion.identity);
            activeBarrier.transform.SetParent(transform); // Stick it to the player
        }
    }
}
