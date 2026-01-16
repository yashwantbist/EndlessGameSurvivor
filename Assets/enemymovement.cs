using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f; // Speed of the enemy's movement
    private Transform player; // Reference to the player's Transform
    public int health = 7; // Enemy's health
    public int damage = 2; // Damage the enemy deals to the player

    // Flash-related variables
    private SpriteRenderer spriteRenderer; // Reference to the SpriteRenderer component to modify the color
    public float flashDuration = 0.1f; // Duration of the flash effect (how long the enemy stays red)

    private Coroutine flashRoutine; // Coroutine for handling the flash effect

    void Start()
    {
        // Find the player at the start of the game
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player"); // Find player object by tag

        if (playerObject != null)
        {
            player = playerObject.transform; // Get the player's transform
        }
        else
        {
            Debug.LogError("❌ No GameObject with the tag 'Player' found! Ensure the Player exists and is tagged correctly.");
        }

        // Get the SpriteRenderer component attached to the enemy
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Move the enemy towards the player
        if (player != null)
        {
            // Move the enemy towards the player at the specified speed
            transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        }
    }

    private IEnumerator FlashRoutine()
    {
        // Save the original color of the sprite before flashing
        Color originalColor = spriteRenderer.color;

        // Change the sprite color to red (damage flash)
        spriteRenderer.color = Color.red;
        Debug.Log("Flashing enemy!");  // Debug message to check if it's being triggered

        // Wait for the specified flash duration
        yield return new WaitForSeconds(flashDuration);

        // Restore the original color after the flash duration
        spriteRenderer.color = originalColor;

        flashRoutine = null; // Reset the coroutine reference to allow for a new flash
    }

    // Method to reduce health when the enemy takes damage
    public void TakeDamage(float damage)
    {
        health -= (int)damage;
        Debug.Log("Enemy health: " + health); // Log health after taking damage

        // Start the flash effect when the enemy takes damage
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine); // Stop any ongoing flash effect before starting a new one
        }
        flashRoutine = StartCoroutine(FlashRoutine()); // Start the flash routine

        // Check if the enemy's health is zero or less, then die
        if (health <= 0)
        {
            Debug.Log("Enemy Died!"); // Log when enemy dies
            Die(); // Call the Die method
        }
    }

    // Method to handle enemy death
    private void Die()
    {
        // If a flash effect is running, stop it and reset the color
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine); // Stop flashing
            spriteRenderer.color = Color.white; // Reset color
        }

        // Destroy the enemy game object
        Destroy(gameObject); // Remove the enemy from the scene
    }

    // Handle collisions with projectiles or the player
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If the enemy collides with the player
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Enemy collided with the player!");
            PlayerMovement playerMovement = collision.gameObject.GetComponent<PlayerMovement>(); // Get the PlayerMovement script from the player
            if (playerMovement != null)
            {
                playerMovement.TakeDamage(damage); // Deal damage to the player
            }
        }

        // If the enemy collides with a projectile
        if (collision.gameObject.CompareTag("Projectile"))
        {
            Debug.Log("Projectile hit: " + collision.gameObject.name);
            Destroy(collision.gameObject); // Destroy the projectile after it hits the enemy
            TakeDamage(5); // Apply damage to the enemy when hit by a projectile
        }
    }
}
