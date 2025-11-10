using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pausePanel; // Assign your PausePanel in Inspector

    private bool isPaused = false;

    /// <summary>
    /// Call this from the PauseButton (your custom image button)
    /// </summary>
    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f; // Freeze the game
            if (pausePanel != null)
                pausePanel.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f; // Resume the game
            if (pausePanel != null)
                pausePanel.SetActive(false);
        }
    }

    /// <summary>
    /// Resume button inside the pause panel
    /// </summary>
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    /// <summary>
    /// Exit button inside the pause panel
    /// </summary>
    public void ExitToMenu()
    {
        Time.timeScale = 1f; // Reset time scale
        SceneManager.LoadScene("MainMenu"); // Replace with your MainMenu scene name
    }
}
