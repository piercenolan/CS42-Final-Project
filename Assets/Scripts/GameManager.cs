using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private bool gameOver = false;
    private string lastSceneName = "";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // persist across scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Call this when player dies
    public void GameOver()
    {
        if (gameOver) return;
        gameOver = true;

        // Remember which level we came from
        lastSceneName = SceneManager.GetActiveScene().name;

        // Make sure time is normal
        Time.timeScale = 1f;

        // Load the GameOver scene
        SceneManager.LoadScene("GameOver");
    }

    // Called when Retry button is pressed
    public void RestartLevel()
    {
        if (string.IsNullOrEmpty(lastSceneName))
        {
            // fallback: reload current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            SceneManager.LoadScene(lastSceneName);
        }

        // reset flags
        gameOver = false;
    }

    // Optional: if you want a direct "go to main menu" function
    public void LoadMainMenu(string menuSceneName)
    {
        SceneManager.LoadScene(menuSceneName);
        gameOver = false;
    }
}
