using System.Collections;
using UnityEngine;

public class AutoAttack : MonoBehaviour
{
    public GameObject projectilePrefab; // The projectile prefab to be fired
    public float attackCooldown = 1f; // Cooldown time between attacks (in seconds)
    public float projectileSpeed = 5f; // Speed at which the projectile moves
    public float maxAttackDistance = 10f; // Max distance to shoot at an enemy

    // Start is called when the game begins
    private void Start()
    {
        // Start the AutoFire coroutine which continuously fires projectiles at intervals
        StartCoroutine(AutoFire());
    }

    // Coroutine that runs indefinitely to fire projectiles at intervals
    IEnumerator AutoFire()
    {
        // Continuously fire projectiles with a cooldown between each shot
        while (true)
        {
            yield return new WaitForSeconds(attackCooldown); // Wait for the attack cooldown period
            FireProjectile(); // Call the FireProjectile method to fire a projectile
        }
    }

    // Method to fire a projectile
    void FireProjectile()
    {
        // Check if there is no projectile prefab, if so, return and do nothing
        if (projectilePrefab == null) return;

        // Find the nearest enemy to target
        GameObject nearestEnemy = FindNearestEnemy();
        if (nearestEnemy == null) return; // If no enemy is found, do nothing

        // Calculate the distance to the nearest enemy
        float distanceToEnemy = Vector2.Distance(transform.position, nearestEnemy.transform.position);

        // Only fire if the enemy is within the max attack distance
        if (distanceToEnemy <= maxAttackDistance)
        {
            // Calculate the direction from the player to the nearest enemy
            Vector2 fireDirection = (nearestEnemy.transform.position - transform.position).normalized;

            // Instantiate the projectile at the player's position
            GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

            // Calculate the angle between the player and the enemy for proper projectile rotation
            float angle = Mathf.Atan2(fireDirection.y, fireDirection.x) * Mathf.Rad2Deg;
            projectile.transform.rotation = Quaternion.Euler(0, 0, angle); // Rotate the projectile to face the enemy

            // Get the Rigidbody2D component of the projectile to apply velocity
            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Apply velocity to the projectile in the direction of the enemy
                rb.linearVelocity = fireDirection * projectileSpeed; // Correct way to apply movement velocity
            }

            // Destroy the projectile after 3 seconds to prevent it from lingering
            Destroy(projectile, 3f);
        }
    }

    // Method to find the nearest enemy to the player
    GameObject FindNearestEnemy()
    {
        // Find all game objects tagged as "Enemy"
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearestEnemy = null; // Variable to store the nearest enemy
        float minDistance = Mathf.Infinity; // Initialize the minimum distance to infinity

        // Loop through each enemy to find the one closest to the player
        foreach (GameObject enemy in enemies)
        {
            // Calculate the distance between the player and this enemy
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            // If this enemy is closer than the previously found closest enemy, update nearestEnemy
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy;
            }
        }

        // Return the nearest enemy (or null if no enemies were found)
        return nearestEnemy;
    }
}