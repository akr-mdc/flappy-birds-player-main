using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Start()
    {
        if (ScoreManager.instance != null && scoreText != null)
        {
            scoreText.text = "Score: " + ScoreManager.instance.GetScore();
        }
    }

    public void Retry()
    {
        SceneManager.LoadScene("InGame");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
