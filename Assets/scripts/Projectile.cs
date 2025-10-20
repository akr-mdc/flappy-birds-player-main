using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 2f;
    public int damage = 1;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Checa se é inimigo normal
        if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject); // destrói o inimigo
            Destroy(gameObject);           // destrói o projétil
            if (ScoreManager.instance != null)
                ScoreManager.instance.AddScore(10);
        }
        // Checa se é boss
        else if (collision.CompareTag("Boss"))
        {
            collision.GetComponent<BossController>()?.TakeDamage(1);
            Destroy(gameObject);           // projétil é destruído
 
        }
    }



}
