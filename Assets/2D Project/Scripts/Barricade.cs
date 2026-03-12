using UnityEngine;

/// <summary>
/// Shrinks when hit by either bullet type.
/// Triggers game over if an enemy reaches it.
/// </summary>
public class Barricade : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 4;

    private int     currentHealth;
    private Vector3 originalScale;

    void Start()
    {
        currentHealth = maxHealth;
        originalScale = transform.localScale;
    }

    public void TakeDamage()
    {
        currentHealth--;
        Debug.Log($"Barricade hit! Health remaining: {currentHealth}");

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
            return;
        }

        float t = (float)currentHealth / maxHealth;
        transform.localScale = originalScale * t;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Barricade trigger: {other.gameObject.name} tag={other.gameObject.tag}");

        if (other.CompareTag("PlayerBullet") || other.CompareTag("EnemyBullet"))
        {
            Destroy(other.gameObject);
            TakeDamage();
        }
        else if (other.CompareTag("Enemy"))
        {
            // Enemies have reached the barricade line — trigger game over
            GameManager.TriggerGameOver();
        }
    }
}
