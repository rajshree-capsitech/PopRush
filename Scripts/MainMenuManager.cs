using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Name of the main gameplay scene")]
    public string gameSceneName = "GameScene"; // Replace with your actual game scene name

    /// <summary>
    /// Call this function when the Play button is pressed
    /// </summary>
    public void PlayGame()
    {
        // Load the main game scene
        SceneManager.LoadScene(gameSceneName);
    }

    /// <summary>
    /// Call this function when the Exit button is pressed
    /// </summary>
    public void ExitGame()
    {
        // Quit the application
        Application.Quit();

        // Only works in editor for testing
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif

        Debug.Log("Exit button pressed: Game closed");
    }
}

