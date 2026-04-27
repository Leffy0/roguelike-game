using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int hp = 3;
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;

        if (hp <= 0)
        {
            if (gameManager != null)
            {
                gameManager.AddScore(1);
            }

            Destroy(gameObject);
        }
    }

    public void SetHp(int newHp)
    {
        hp = newHp;
    }
}