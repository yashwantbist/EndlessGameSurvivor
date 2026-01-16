using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int value = 1; // Amount of gems this gives (customizable in Inspector)

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GemManager.Instance.CollectGem(value); // Pass an int
            Destroy(gameObject); // Remove gem after collection
        }
    }
}
