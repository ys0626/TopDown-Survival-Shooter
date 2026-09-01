using UnityEngine;

public class SpawnerX : MonoBehaviour
{
    public SpawnEntry[] earlyEnemyPool;   // 시간 전환 전 적 후보군
    public SpawnEntry[] lateEnemyPool;    // 시간 전환 후 적 후보군
    public SpawnEntry[] itemPool;         // 아이템 후보군 (시간 구분 없이 공용)

    [Range(0f, 1f)]
    public float itemSpawnChance = 0.05f;  // 이번 틱에서 아이템이 나올 확률 (기본 5%)

    public float typeSwitchCountdown = 100f; // 이 시간 이하로 남으면 lateEnemyPool로 전환

    float spawnInterval;
    float coolTime;
    Vector2 spawnPosition;
    bool useLatePool;

    void Start()
    {
        spawnInterval = 2.0f;
        coolTime = 0f;
        spawnPosition = Vector2.zero;
        useLatePool = false;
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
                return; // 화면 밖이면 스폰하지 않음
            }

            if (spawnPosition.y >= 4 || spawnPosition.y <= -23)
            {
                return; // 화면 밖이면 스폰하지 않음
            }

            spawnPosition.x = Random.Range(-1.3f, 1.3f); // X축 위치를 무작위로 설정

            GameObject prefab;
            if (itemPool != null && itemPool.Length > 0 && Random.value < itemSpawnChance)
            {
                prefab = SpawnUtility.GetWeightedRandomPrefab(itemPool);
            }
            else
            {
                var enemyPool = useLatePool ? lateEnemyPool : earlyEnemyPool;
                prefab = SpawnUtility.GetWeightedRandomPrefab(enemyPool);
            }

            if (prefab != null)
            {
                Instantiate(prefab, spawnPosition, transform.rotation);
            }
        }

        if (GameManager.instance.gameCountdown <= typeSwitchCountdown)
        {
            useLatePool = true;
        }
    }
}
