using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 2f;
    public float spawnRange = 5f;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        if (gameManager != null && gameManager.isGameOver) return;

        if (enemyPrefab == null)
        {
            Debug.LogError("enemyPrefab이 비어있음!");
            return;
        }

        Vector2 randomPos = new Vector2(
            Random.Range(-spawnRange, spawnRange),
            Random.Range(-spawnRange, spawnRange)
        );

        GameObject enemy = Instantiate(enemyPrefab, randomPos, Quaternion.identity);

        int level = 0;
        if (gameManager != null)
        {
            level = gameManager.score / 5; // 점수 5당 1레벨 증가
        }

        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        EnemyMove enemyMove = enemy.GetComponent<EnemyMove>();

        if (enemyHealth != null)
        {
            enemyHealth.SetHp(3 + level); // 기본 hp 3, 점수 오를수록 증가
        }

        if (enemyMove != null)
        {
            enemyMove.SetSpeed(2f + level * 0.5f); // 기본 speed 2, 점수 오를수록 증가
        }
    }
}