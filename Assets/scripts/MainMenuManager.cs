using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        // Mostra a pontuação acumulada do ScoreManager
        if (ScoreManager.instance != null && highScoreText != null)
        {
            highScoreText.text = "Score: " + ScoreManager.instance.GetScore();
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("InGame");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
