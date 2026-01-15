using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    public void LoadMenuScene()
    {
        // 1. Unpause the game in case it was frozen
        Time.timeScale = 1f;

        // 2. Print a message to the Console to prove the button was clicked
        Debug.Log("✅ CLICK SUCCESSFUL! Attempting to load Menu...");

        // 3. Load the first scene in the list (The Menu)
        SceneManager.LoadScene(0);
    }
}