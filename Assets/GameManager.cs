using UnityEngine;
using UnityEngine.SceneManagement; // Allows us to reload the scene
using TMPro; // If you are using TextMeshPro
// using UnityEngine.UI; // Uncomment this line if using Legacy Text

public class GameManager : MonoBehaviour
{
    public static GameManager instance; // Singleton pattern (Easy access)

    public GameObject gameOverPanel;
    public TextMeshProUGUI winnerText; // Change to 'Text' if using Legacy UI

    private bool gameIsOver = false;

    void Awake()
    {
        // This makes sure there is only one Referee
        if (instance == null)
            instance = this;
    }

    void Update()
    {
        // If game is over and they press R
        if (gameIsOver && Input.GetKeyDown(KeyCode.R))
        {
            // Reload the current scene (Restart)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void EndGame(string loserName)
    {
        if (gameIsOver) return;

        gameIsOver = true;
        gameOverPanel.SetActive(true);

        // If the loser is "Player", that means Player 1 died -> RED WINS
        if (loserName == "Player")
        {
            winnerText.text = "RED PLAYER WINS!\nPRESS R TO RESTART";
            winnerText.color = Color.red;
        }
        else
        {
            // If anyone else died (Player 2), that means Player 1 won -> BLACK WINS
            winnerText.text = "BLACK PLAYER WINS!\nPRESS R TO RESTART";
            winnerText.color = Color.black; // Change color to Black
        }
    }
}