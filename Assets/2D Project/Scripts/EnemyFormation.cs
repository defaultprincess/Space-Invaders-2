using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns a grid of green box enemies and drives their movement.
///
/// Movement: DISCRETE STEPS per time interval (5-pt option).
///   Right until edge → drop down + reverse → left until edge → repeat.
///   Step interval shrinks as enemies are killed so the group speeds up.
///
/// Shooting: a random alive enemy fires a bullet periodically.
/// </summary>
public class EnemyFormation : MonoBehaviour
{
    [Header("Enemy Prefabs (index 0=Large, 1=Medium, 2=Small)")]
    [Tooltip("Three green box prefabs, each with Enemy.cs and EnemyType set")]
    public GameObject[] enemyPrefabs = new GameObject[3];

    [Header("Formation Layout")]
    public int     columns    = 11;
    public int     rows       = 5;
    public float   spacingX   = 1.2f;
    public float   spacingY   = 1.0f;
    public Vector2 startPos   = new Vector2(-6f, 2.5f);

    [Header("Discrete-Step Movement")]
    public float stepSize          = 0.3f;
    public float stepDown          = 0.5f;
    public float baseStepInterval  = 0.8f;   // seconds between steps (full formation)
    public float minStepInterval   = 0.08f;  // seconds between steps (last enemy)
    public float edgeLimit         = 6.5f;

    [Header("Enemy Shooting")]
    public GameObject enemyBulletPrefab;
    public float      shootInterval = 1.5f;

    // ── Runtime ───────────────────────────────────────────────────────────────

    private List<Enemy> aliveEnemies = new List<Enemy>();
    private int   direction    = 1;   // +1 right, -1 left
    private int   totalEnemies = 0;

    // ─────────────────────────────────────────────────────────────────────────

    void Start()
    {
        SpawnFormation();
        totalEnemies = aliveEnemies.Count;

        Enemy.OnEnemyDied += HandleEnemyDied;

        StartCoroutine(StepMoveRoutine());
        StartCoroutine(EnemyShootRoutine());
    }

    void OnDestroy()
    {
        Enemy.OnEnemyDied -= HandleEnemyDied;
    }

    // ── Spawn ─────────────────────────────────────────────────────────────────

    void SpawnFormation()
    {
        for (int row = 0; row < rows; row++)
        {
            // Row 0 = Small (30 pts), rows 1-2 = Medium (20 pts), rows 3-4 = Large (10 pts)
            int typeIndex = (row == 0) ? 2 : (row <= 2) ? 1 : 0;
            typeIndex = Mathf.Clamp(typeIndex, 0, enemyPrefabs.Length - 1);

            for (int col = 0; col < columns; col++)
            {
                Vector3 pos = new Vector3(
                    startPos.x + col * spacingX,
                    startPos.y - row * spacingY,
                    0f);

                GameObject go = Instantiate(enemyPrefabs[typeIndex], pos, Quaternion.identity, transform);

                Enemy e = go.GetComponent<Enemy>();
                if (e != null) aliveEnemies.Add(e);
            }
        }
    }

    // ── Event ─────────────────────────────────────────────────────────────────

    void HandleEnemyDied(int score, Enemy.EnemyType type)
    {
        aliveEnemies.RemoveAll(e => e == null);
    }

    // ── Discrete Step Movement ────────────────────────────────────────────────

    IEnumerator StepMoveRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(CurrentInterval());

            aliveEnemies.RemoveAll(e => e == null);
            if (aliveEnemies.Count == 0) yield break;

            // Check edge
            bool hitEdge = false;
            foreach (Enemy e in aliveEnemies)
            {
                if (e == null) continue;
                float nextX = e.transform.position.x + stepSize * direction;
                if (nextX > edgeLimit || nextX < -edgeLimit) { hitEdge = true; break; }
            }

            if (hitEdge)
            {
                foreach (Enemy e in aliveEnemies)
                    if (e != null) e.transform.position += Vector3.down * stepDown;
                direction *= -1;
            }
            else
            {
                Vector3 delta = Vector3.right * stepSize * direction;
                foreach (Enemy e in aliveEnemies)
                    if (e != null) e.transform.position += delta;
            }
        }
    }

    float CurrentInterval()
    {
        if (totalEnemies <= 0) return baseStepInterval;
        float t = 1f - (aliveEnemies.Count / (float)totalEnemies);
        return Mathf.Lerp(baseStepInterval, minStepInterval, t);
    }

    // ── Shooting ──────────────────────────────────────────────────────────────

    IEnumerator EnemyShootRoutine()
    {
        yield return new WaitForSeconds(Random.Range(0.5f, shootInterval));

        while (true)
        {
            aliveEnemies.RemoveAll(e => e == null);
            if (aliveEnemies.Count == 0) yield break;

            if (enemyBulletPrefab != null)
            {
                Enemy shooter = aliveEnemies[Random.Range(0, aliveEnemies.Count)];
                if (shooter != null)
                    Instantiate(enemyBulletPrefab, shooter.transform.position, Quaternion.identity);
            }

            yield return new WaitForSeconds(shootInterval * Random.Range(0.7f, 1.3f));
        }
    }
}
