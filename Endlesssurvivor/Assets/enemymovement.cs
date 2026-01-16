using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Enemy Settings")]
    public float speed = 2f;             // Speed of the enemy's movement
    public int health = 7;               // Enemy's health
    public int damage = 2;               // Damage the enemy deals to the player

    private Transform player;            // Reference to the player's Transform
    private SpriteRenderer spriteRenderer; // Reference to the SpriteRenderer component for flashing effect

    [Header("Flash Effect")]
    public float flashDuration = 0.1f;   // Duration the enemy flashes red when hit
    private Coroutine flashRoutine;      // Stores the current flash coroutine

    [Header("Collectible Drop Settings")]
    public GameObject collectiblePrefab;     // Prefab to drop when the enemy dies (e.g. coin/gem)
    [Range(0f, 1f)] public float dropChance = 0.6f; // 60% chance to drop a collectible

    void Start()
    {
        // Find the player in the scene using the "Player" tag
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("No GameObject with the tag 'Player' found! Make sure the player is tagged correctly.");
        }

        // Get reference to the sprite renderer for flash effect
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Move the enemy toward the player's position
        if (player != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
    }

    // Coroutine to flash red when the enemy takes damage
    private IEnumerator FlashRoutine()
    {
        Color originalColor = spriteRenderer.color; // Save original color
        spriteRenderer.color = Color.red;           // Flash red
        yield return new WaitForSeconds(flashDuration); // Wait for flash duration
        spriteRenderer.color = originalColor;       // Reset to original color
        flashRoutine = null;
    }

    // Method to handle taking damage
    public void TakeDamage(float damage)
    {
        health -= (int)damage; // Reduce health
        Debug.Log("Enemy health: " + health);

        // Start or restart the flash effect
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRoutine());

        // Check if enemy should die
        if (health <= 0)
        {
            Debug.Log("Enemy Died!");
            Die();
        }
    }

    // Method to handle death
    private void Die()
    {
        // Stop flash if still running
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            spriteRenderer.color = Color.white; // Reset color
        }

        // Notify the spawner that this enemy died
        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (spawner != null)
        {
            spawner.EnemyDied(); // Decrease active enemy count
        }

        // Random chance to drop a collectible
        if (collectiblePrefab != null && Random.value < dropChance)
        {
            Instantiate(collectiblePrefab, transform.position, Quaternion.identity);
        }

        // Destroy this enemy GameObject
        Destroy(gameObject);
    }

    // Handle collision with player or projectile
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Deal damage to player on contact
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Enemy collided with the player!");
            PlayerMovement playerMovement = collision.gameObject.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.TakeDamage(damage);
            }
        }

        // Take damage if hit by projectile
        if (collision.gameObject.CompareTag("Projectile"))
        {
            Debug.Log("Projectile hit: " + collision.gameObject.name);
            Destroy(collision.gameObject); // Destroy the projectile
            TakeDamage(5); // Take damage (you can adjust this value)
        }
    }
}