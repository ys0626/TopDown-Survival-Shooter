using UnityEngine;

public class EnemySpawnerX : MonoBehaviour
{
    public GameObject enemyPrefab1;
    public GameObject enemyPrefab2;
    float spawnInterval;
    float coolTime;
    Vector2 spawnPosition;

    public int enemyType; //외부에서 적 타입 설정 가능

    void Start()
    {
        spawnInterval = 2.0f;
        coolTime = 0f;
        spawnPosition = Vector2.zero;
        enemyType = 0; //기본값 0
    }

    void Update()
    {
        coolTime += Time.deltaTime;

        if (coolTime >= spawnInterval)
        {
            coolTime = 0f;
            spawnPosition = transform.position;

            if (spawnPosition.x >= 9 || spawnPosition.x <= -28)
            {
                return; //화면 밖에서는 스폰하지 않음
            }

            if (spawnPosition.y >= 4 || spawnPosition.y <= -23)
            {
                return; //화면 밖에서는 스폰하지 않음
            }

            spawnPosition.x = Random.Range(-1.3f, 1.3f); //x 좌표 랜덤 설정

            if (enemyType == 0)
            {
                Instantiate(enemyPrefab1, spawnPosition, transform.rotation);
            }
            if (enemyType == 1)
            {
                Instantiate(enemyPrefab2, spawnPosition, transform.rotation);
            }
        }

        if (GameManager.instance.gameCountdown <= 100)
        {
            enemyType = 1; //100초 이하일 때 적 타입 1로 변경
        }
    }
}
