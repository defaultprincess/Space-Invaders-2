using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Attach to an empty GameObject in the Credits scene.
/// Automatically returns to MainMenu after 5 seconds.
/// </summary>
public class CreditsManager : MonoBehaviour
{
    public float displayDuration = 5f;

    private float _timer;

    void Start()
    {
        _timer = displayDuration;
    }

    void Update()
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0f)
        {
            SceneManager.LoadScene(GameManager.SCENE_MAIN_MENU);
        }
    }
}
