using System.Collections;  // Make sure this is at the top
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance; // Singleton instance
    public float baseMoveSpeed = 5f; // Base movement speed
    private float currentMoveSpeed; // Current movement speed (can be modified by power-ups)
    private Rigidbody2D rb; // Reference to the player's Rigidbody2D for physics-based movement
    private Vector2 movement; // Variable to store movement input

    public int health = 10; // Player's health
    private bool isDead = false; // Track whether the player is dead

    public Material flashMaterial; // Optional: Material to apply during flash effect
    private Material originalMaterial; // To store the original material to restore after flashing
    private Renderer[] renderers; // Store all renderers of the player (including child objects)
    private Coroutine flashRoutine; // Coroutine to handle the flashing effect
    public float flashDuration = 0.1f; // Duration of the flash effect

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Get the Rigidbody2D component for physics movement
        renderers = GetComponentsInChildren<Renderer>(); // Get all the renderers of the player and its children
        if (renderers.Length > 0)
        {
            originalMaterial = renderers[0].material; // Assume all parts use the same material and store the original one
        }

        currentMoveSpeed = baseMoveSpeed; // Initialize current speed with base speed
    }

    void Update()
    {
        if (isDead) return; // Stop player movement if the player is dead

        // Get movement input from the player (horizontal and vertical axes)
        movement.x = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right Arrow for horizontal movement
        movement.y = Input.GetAxisRaw("Vertical");   // W/S or Up/Down Arrow for vertical movement
        movement.Normalize(); // Normalize the movement vector to prevent faster diagonal movement
    }

    void FixedUpdate()
    {
        if (isDead) return; // Stop player movement if the player is dead

        // Apply the movement to the Rigidbody2D's linear velocity for smooth physics-based movement
        rb.linearVelocity = movement * currentMoveSpeed; // Move the player based on input and current move speed
    }

    // Function that is called when the player takes damage
    public void TakeDamage(int damage)
    {
        health -= damage; // Subtract the damage from the player's health
        Debug.Log("Player took " + damage + " damage! Remaining health: " + health);

        if (health <= 0 && !isDead) // If health is zero or less and the player is not already dead
        {
            isDead = true; // Mark the player as dead
            Debug.Log("Player has died!");
            Time.timeScale = 0; // Freeze the game (pause the game)
            // Optionally, show a Game Over screen or trigger level restart logic here
        }
        else
        {
            Flash(); // Trigger the flash effect when the player takes damage
        }
    }

    // Method to trigger the flash effect
    public void Flash()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine); // Stop any ongoing flash effect to restart it
        }
        flashRoutine = StartCoroutine(FlashRoutine()); // Start the flash coroutine
    }

    // Coroutine to handle the flashing effect
    private IEnumerator FlashRoutine()
    {
        // Apply the flash material to all renderers (this will cause the player to "flash" by changing their material)
        foreach (var renderer in renderers)
        {
            renderer.material = flashMaterial; // Apply the flash material to the renderer
        }

        // Wait for the specified duration before ending the flash
        yield return new WaitForSeconds(flashDuration);

        // After the flash duration, restore the original material
        foreach (var renderer in renderers)
        {
            renderer.material = originalMaterial; // Restore the original material
        }
    }

    // Method to increase the player's movement speed
    public void IncreaseSpeed(float multiplier)
    {
        currentMoveSpeed = baseMoveSpeed * multiplier; // Multiply base speed by the multiplier
    }

    // Method to reset the player's speed (can be used when the power-up ends)
    public void ResetSpeed()
    {
        currentMoveSpeed = baseMoveSpeed; // Reset to base speed
    }
}