using UnityEngine;
using UnityEngine.SceneManagement; 

public class StickManMenu : MonoBehaviour // <--- Note the new name
{
    [Header("Screens")]
    public GameObject creditsWindow; 

    [Header("Scene To Load")]
    // Make sure this matches your game scene name exactly!
    public string gameSceneName = "SampleScene"; 

    public void Play1vs1()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void PlayAI()
{
    SceneManager.LoadScene(2); // Loads "AI_Scene" (Check your Build Profiles index!)
}

    public void OpenCredits()
    {
        creditsWindow.SetActive(true);
    }

    public void CloseCredits()
    {
        creditsWindow.SetActive(false);
    }

    public void ExitGame()
    {
        Debug.Log("Exiting Game...");
        Application.Quit();
    }
    
}