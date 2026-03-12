using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Central game manager.
/// Exposes a static TriggerGameOver() so any system (Barricade, Enemy, etc.)
/// can end the game without needing a direct reference.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Score UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    [Header("Score Advance Table")]
    public GameObject scoreAdvancePanel;
    public float advancePanelDuration = 3f;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public float restartDelay = 2f;

    private const string HighScoreKey = "HighScore_SpaceInvaders";

    private int  score;
    private int  highScore;
    private bool gameOver;

    // Static reference so any script can call GameManager.TriggerGameOver()
    private static GameManager instance;

    // Scene name constants
    public const string SCENE_MAIN_MENU = "MainMenu";
    public const string SCENE_MAIN_GAME = "MainGame";
    public const string SCENE_CREDITS   = "Credits";

    // ─────────────────────────────────────────────────────────────────────────

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        Enemy.OnEnemyDied   += HandleEnemyDied;
        Player.OnPlayerDied += HandlePlayerDied;

        RefreshUI();

        if (scoreAdvancePanel != null)
        {
            scoreAdvancePanel.SetActive(true);
            StartCoroutine(HideAdvancePanel());
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void OnDestroy()
    {
        Enemy.OnEnemyDied   -= HandleEnemyDied;
        Player.OnPlayerDied -= HandlePlayerDied;
    }

    // ── Static entry point ────────────────────────────────────────────────────

    /// <summary>
    /// Call from any script to end the game (e.g. enemies reach the barricades).
    /// </summary>
    public static void TriggerGameOver()
    {
        if (instance != null)
            instance.HandleGameOver();
    }

    // ── Event Handlers ────────────────────────────────────────────────────────

    void HandleEnemyDied(int points, Enemy.EnemyType type)
    {
        if (gameOver) return;

        score += points;
        Debug.Log($"Enemy killed ({type}): +{points} pts  |  Score: {score}");

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }

        RefreshUI();
    }

    void HandlePlayerDied()
    {
        HandleGameOver();
    }

    void HandleGameOver()
    {
        if (gameOver) return;
        gameOver = true;

        Debug.Log("Game Over!");

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        StartCoroutine(WaitThenGoToCredits());
    }

    // ── UI ────────────────────────────────────────────────────────────────────

    void RefreshUI()
    {
        if (scoreText     != null) scoreText.text     = score.ToString("D4");
        if (highScoreText != null) highScoreText.text = highScore.ToString("D4");
    }

    // ── Coroutines ────────────────────────────────────────────────────────────

    IEnumerator HideAdvancePanel()
    {
        float elapsed = 0f;
        while (elapsed < advancePanelDuration)
        {
            elapsed += Time.deltaTime;
            if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) break;
            if (Mouse.current    != null && Mouse.current.leftButton.wasPressedThisFrame) break;
            yield return null;
        }

        if (scoreAdvancePanel != null)
            scoreAdvancePanel.SetActive(false);
    }

    IEnumerator WaitThenGoToCredits()
    {
        yield return new WaitForSeconds(restartDelay);

        while (true)
        {
            if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) break;
            if (Mouse.current    != null && Mouse.current.leftButton.wasPressedThisFrame) break;
            yield return null;
        }

        SceneManager.LoadScene(SCENE_CREDITS);
    }

    public int  Score      => score;
    public int  HighScore  => highScore;
    public bool IsGameOver => gameOver;
}
