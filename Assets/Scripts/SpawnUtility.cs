using UnityEngine;

[System.Serializable]
public class SpawnEntry
{
    public GameObject prefab;
    [Min(0f)] public float weight = 1f;
}

public static class SpawnUtility
{
    // 가중치 기반 랜덤 추첨 (weight가 높을수록 많이 선택됨)
    public static GameObject GetWeightedRandomPrefab(SpawnEntry[] pool)
    {
        if (pool == null || pool.Length == 0) return null;

        float totalWeight = 0f;
        foreach (var e in pool) totalWeight += e.weight;
        if (totalWeight <= 0f) return null;

        float r = Random.Range(0f, totalWeight);
        foreach (var e in pool)
        {
            if (r < e.weight) return e.prefab;
            r -= e.weight;
        }
        return pool[pool.Length - 1].prefab;
    }
}
