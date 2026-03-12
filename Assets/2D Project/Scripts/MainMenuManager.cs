using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Attach to an empty GameObject in the MainMenu scene.
/// Wire the START button's OnClick event to StartGame().
/// Enemy idle animations are handled automatically by their Animator components.
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    // Called by the START button's OnClick event in the Inspector
    public void StartGame()
    {
        SceneManager.LoadScene(GameManager.SCENE_MAIN_GAME);
    }
}
