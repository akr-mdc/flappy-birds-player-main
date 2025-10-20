using UnityEngine;
using UnityEngine.SceneManagement;

public class BossController : MonoBehaviour
{
    public int maxHealth = 200;
    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Boss derrotado! Vitória!");

        // Adiciona pontos ao ScoreManager
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddScore(250);
        }

        Destroy(gameObject);

        // Carrega a cena de vitória
        SceneManager.LoadScene("VictoryScene");
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerProjectile"))
        {
            TakeDamage(1); // Cada projétil causa 1 de dano
            Destroy(collision.gameObject);
        }
    }
}
