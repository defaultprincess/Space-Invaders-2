using UnityEngine;

/// <summary>
/// Player bullet. Uses OnTriggerEnter2D — make sure the BoxCollider2D
/// on this prefab has "Is Trigger" checked in the Inspector.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 10f;

    public System.Action OnBulletDestroyed;

    void Start()
    {
        Rigidbody2D rb  = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.up * speed;
        Debug.Log("Wwweeeeee");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Bullet hit: {other.gameObject.name} tag={other.gameObject.tag}");

        if (other.CompareTag("Enemy") || other.CompareTag("Barricade"))
        {
            SelfDestruct();
        }
    }

    void OnBecameInvisible() => SelfDestruct();

    void SelfDestruct()
    {
        OnBulletDestroyed?.Invoke();
        Destroy(gameObject);
    }
}
