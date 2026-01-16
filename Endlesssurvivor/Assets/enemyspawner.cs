using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab; // Prefab of the enemy to spawn
    public Transform player; // Reference to the player's transform to spawn enemies near them
    public float spawnRate = 1.5f; // Time interval between enemy spawns
    public float spawnDistance = 7f; // Distance from the player to spawn enemies
    public int maxEnemies = 50; // Maximum number of enemies to spawn (prevents infinite spawning)

    private int currentEnemyCount = 0; // Keeps track of the current number of enemies in the scene

    void Start()
    {
        // Repeatedly call the SpawnEnemy method with a delay of 1 second, repeating every spawnRate seconds
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnRate);
    }

    void SpawnEnemy()
    {
        // Check if the player exists; if not, try to find the player by its tag
        if (player == null)
        {
            player = GameObject.FindWithTag("Player")?.transform; // Find player by its tag
        }

        // If player is still null, log an error and return
        if (player == null)
        {
            Debug.LogError("❌ Player not found for spawning enemies.");
            return;
        }

        // Randomly select a position near the player, within a circle of radius spawnDistance
        Vector2 spawnPosition = (Vector2)player.position + Random.insideUnitCircle.normalized * spawnDistance;

        // Check if the spawn position is occupied by another collider (e.g., another enemy or obstacle)
        Collider2D hitCollider = Physics2D.OverlapCircle(spawnPosition, 0.5f); // Adjust radius as needed
        if (hitCollider != null)
        {
            // If the position is occupied, log a warning and skip this spawn
            Debug.LogWarning("⚠️ Spawn position occupied, trying again...");
            return; // Try again on the next spawn
        }

        // Instantiate a new enemy at the calculated spawn position
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }

    // This method is called when an enemy dies
    protected virtual void Die()
    {
        // Find the EnemySpawner instance and notify it that an enemy has died, so it can update the count
        FindFirstObjectByType<EnemySpawner>()?.EnemyDied(); // Call EnemyDied on the spawner

        // Optionally play the death animation or sound (if any)
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Die"); // Trigger the death animation
        }

        // Disable the collider and Rigidbody2D to stop the enemy from interacting with the world
        GetComponent<Collider2D>().enabled = false; // Disable collision
        GetComponent<Rigidbody2D>().simulated = false; // Stop the physics simulation

        // Destroy the enemy object after a delay to allow animations or effects to play out
        Destroy(gameObject, 1f); // Destroy the object 1 second after death animation starts
    }

    // Call this method when an enemy dies to decrement the enemy count
    public void EnemyDied()
    {
        currentEnemyCount = Mathf.Max(0, currentEnemyCount - 1); // Decrease enemy count and ensure it doesn't go negative
    }
}
