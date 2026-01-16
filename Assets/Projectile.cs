using UnityEngine;

public class Projectile : MonoBehaviour
{
    public int damage = 5; // The amount of damage dealt to enemies when the projectile hits them

    // This method is triggered when the projectile collides with another object
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object collided with has the "Enemy" tag
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Log the name of the enemy that the projectile collided with for debugging purposes
            Debug.Log("Projectile hit: " + collision.gameObject.name);

            // Try to get the EnemyMovement script attached to the enemy
            EnemyMovement enemy = collision.gameObject.GetComponent<EnemyMovement>();
            if (enemy != null)
            {
                // If the enemy has the EnemyMovement component, apply the damage
                enemy.TakeDamage(damage); // The damage value is adjustable in the Inspector
            }

            // Destroy the projectile after it hits the enemy (to remove it from the game world)
            Destroy(gameObject); // This ensures that the projectile is removed upon collision
        }
    }
}
