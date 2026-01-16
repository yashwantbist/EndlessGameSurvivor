using UnityEngine;

public class ThrowingKnife : MonoBehaviour
{
    public static ThrowingKnife Instance; // Singleton instance
    public GameObject knifePrefab; // Prefab for throwing knife
    public float knifeSpeed = 10f; // Speed of the thrown knife

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void Activate()
    {
        // Instantiate the knife and throw it in the direction the player is facing
        GameObject knife = Instantiate(knifePrefab, transform.position, Quaternion.identity);
        Vector2 direction = transform.right; // Direction player is facing (assuming player is facing right)
        knife.GetComponent<Rigidbody2D>().linearVelocity = direction * knifeSpeed;
    }
}