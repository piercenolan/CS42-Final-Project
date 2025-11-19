using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // called when the Play button is clicked
    public void PlayGame()
    {
        // make sure "Brody Scene" is added to Build Settings
        SceneManager.LoadScene("Brody Scene");
    }
}
