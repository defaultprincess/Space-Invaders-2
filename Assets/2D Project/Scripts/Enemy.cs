using UnityEngine;

/// <summary>
/// Green box enemy. Uses OnTriggerEnter2D to detect player bullets.
/// The enemy's BoxCollider2D does NOT need to be a trigger —
/// the bullet's collider is the trigger.
/// </summary>
public class Enemy : MonoBehaviour
{
    public enum EnemyType { Large = 0, Medium = 1, Small = 2, Mystery = 3 }

    [Header("Type")]
    public EnemyType enemyType = EnemyType.Large;

    public static event System.Action<int, EnemyType> OnEnemyDied;
    
    private Animator _animator;
    void Start() { _animator = GetComponent<Animator>(); }

    public int GetScore()
    {
        switch (enemyType)
        {
            case EnemyType.Small:   return 30;
            case EnemyType.Medium:  return 20;
            case EnemyType.Large:   return 10;
            case EnemyType.Mystery: return Random.Range(1, 8) * 50;
            default:                return 10;
        }
    }

    // Bullet is a trigger so this fires when the bullet overlaps the enemy
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Enemy hit by: {other.gameObject.name} tag={other.gameObject.tag}");

        if (other.CompareTag("PlayerBullet"))
        {
            Debug.Log("Ouch!");
            Destroy(other.gameObject);
            Die();
        }
    }

    public void Die()
    {
        GetComponent<Animator>().SetTrigger("Dead");
        OnEnemyDied?.Invoke(GetScore(), enemyType);
        Destroy(gameObject);
        
    }
}
