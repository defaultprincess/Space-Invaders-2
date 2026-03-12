using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// White box player. Moves left/right, fires one bullet at a time.
/// Uses OnTriggerEnter2D for death detection — enemy bullets must have
/// "Is Trigger" checked on their collider.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    [Header("References")]
    public GameObject bulletPrefab;
    public Transform  shootOffsetTransform;

    [Header("Stats")]
    public float moveSpeed      = 5f;
    public float bulletLifetime = 3f;
    public float leftBound      = -6.5f;
    public float rightBound     =  6.5f;

    public static event System.Action OnPlayerDied;

    private bool isDead   = false;
    private bool canShoot = true;

    void Start()
    {
        Rigidbody2D rb  = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints  = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        if (isDead) return;
        HandleMovement();
        HandleShooting();
    }

    void HandleMovement()
    {
        float input = 0f;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed  || Keyboard.current.aKey.isPressed)
                input = -1f;
            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
                input =  1f;
        }

        float newX = Mathf.Clamp(
            transform.position.x + input * moveSpeed * Time.deltaTime,
            leftBound, rightBound);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }

    void HandleShooting()
    {
        if (!canShoot) return;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            GetComponent<Animator>().SetTrigger("Shoot");
            GameObject shot = Instantiate(bulletPrefab, shootOffsetTransform.position, Quaternion.identity);
            Destroy(shot, bulletLifetime);

            Bullet b = shot.GetComponent<Bullet>();
            if (b != null) b.OnBulletDestroyed += () => canShoot = true;

            canShoot = false;
            Debug.Log("Bang!");
        }
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        Debug.Log("Player died!");
        OnPlayerDied?.Invoke();
        Destroy(gameObject, 0.5f);
        GetComponent<Animator>().SetTrigger("Dead");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Player trigger: {other.gameObject.name} tag={other.gameObject.tag}");

        if (other.CompareTag("EnemyBullet"))
        {
            Destroy(other.gameObject);
            Die();
        }
        if (other.CompareTag("Enemy"))
        {
            Die();
        }
    }
}
