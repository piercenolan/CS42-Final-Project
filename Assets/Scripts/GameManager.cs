using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Singleton for easy access

    private bool gameOver = false;

    private void Awake()
    {
        // Singleton setup: ensures only one GameManager exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GameOver()
    {
        if (gameOver) return;

        gameOver = true;
        Debug.Log("💀 Game Over!");

        // Freeze the game (optional)
        Time.timeScale = 0f;

        // TODO: Replace this later with Game Over UI or restart button
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f; // unpause
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}