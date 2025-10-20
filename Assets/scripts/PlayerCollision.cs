using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollision : MonoBehaviour
{
    private bool isDead = false;

    // Referência opcional ao script de movimento do player
    private MonoBehaviour playerMovementScript;

    // Delay antes de carregar a tela de Game Over
    public float deathDelay = 1.5f;

    void Start()
    {
        // Se o player tiver um script de movimento, captura para desativar ao morrer
        playerMovementScript = GetComponent<MonoBehaviour>();
    }

    // Colisão física com inimigos
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isDead && collision.CompareTag("Enemy"))
        {
            Die();
        }

        if (!isDead && collision.CompareTag("DeathZone"))
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("Game Over - carregando cena em " + deathDelay + " segundos");

        // Desabilita movimento do jogador se houver script
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        // Aguarda o delay antes de carregar a GameOverScene
        Invoke("LoadGameOverScene", deathDelay);
    }

    private void LoadGameOverScene()
    {
        // Substitua "GameOverScene" pelo nome exato da sua cena
        SceneManager.LoadScene("GameOverScene");
    }
}
