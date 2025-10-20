using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance; // Singleton
    public int score = 0;
    public TextMeshProUGUI scoreText; // UI na cena principal

    void Awake()
    {
        // Implementa singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // persiste entre cenas
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    // Método para pegar o score atual
    public int GetScore()
    {
        return score;
    }
}
