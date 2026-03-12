using UnityEngine;

/// <summary>
/// Enemy bullet - moves downward.
/// Only handles killing the player directly.
/// Barricade damage is handled by Barricade.cs on the barricade's own trigger.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBullet : MonoBehaviour
{
    public float speed = 5f;

    void Start()
    {
        Rigidbody2D rb    = GetComponent<Rigidbody2D>();
        rb.gravityScale   = 0f;
        rb.linearVelocity = Vector2.down * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"EnemyBullet hit: {other.gameObject.name} tag={other.gameObject.tag}");

        if (other.CompareTag("Player"))
        {
            other.GetComponent<Player>()?.Die();
            Destroy(gameObject);
        }
        else if (other.CompareTag("Barricade"))
        {
            // Barricade.cs also catches this — one of them will fire first.
            // We just destroy ourselves so we don't pass through.
            Destroy(gameObject);
        }
    }

    void OnBecameInvisible() => Destroy(gameObject);
}
