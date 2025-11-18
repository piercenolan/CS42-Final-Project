using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinZone : MonoBehaviour
{
    public string targetTag = "Player";
    public string winSceneName = "GameWon";

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(targetTag) || triggered) return;

        triggered = true;
        Debug.Log("🎉 WinZone triggered by: " + collision.name);

        // Load win scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(winSceneName);

        // Optional: disable player during transition
        collision.gameObject.SetActive(false);
    }
}
