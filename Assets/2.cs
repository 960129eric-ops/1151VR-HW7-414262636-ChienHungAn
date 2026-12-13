using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [System.Serializable]
    public struct CoinEntry
    {
        public string label;
        public GameObject prefab;
        public int value;
        [Min(0f)] public float rate; // 生成權重／比例
    }

    [Header("產生器參數")]
    [Min(0.05f)] public float interval = 1.0f;
    public float fallSpeed = 6.0f;
    public bool isSpawning = true;

    [Header("掉落範圍（以 Factory 位置為中心）")]
    public float spawnY = 12f;
    public float minX = -8f;
    public float maxX = 8f;
    public float minZ = -8f;
    public float maxZ = 8f;

    [Header("金幣 / 銀幣 / 銅幣設定")]
    public CoinEntry[] coins = new CoinEntry[3]
    {
        new CoinEntry { label = "Gold (1000)", value = 1000, rate = 1f },
        new CoinEntry { label = "Silver (100)", value = 100, rate = 3f },
        new CoinEntry { label = "Copper (10)", value = 10, rate = 6f }
    };

    private float timer;

    void Update()
    {
        if (!isSpawning || coins == null || coins.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer -= interval;
            SpawnCoin();
        }
    }

    public void SpawnCoin()
    {
        CoinEntry chosen = PickCoinByRate();
        if (chosen.prefab == null) return;

        Vector3 spawnPos = new Vector3(
            Random.Range(minX, maxX),
            spawnY,
            Random.Range(minZ, maxZ)
        );

        GameObject obj = Instantiate(chosen.prefab, spawnPos, Quaternion.identity);
        FallingCoin coinScript = obj.GetComponent<FallingCoin>();
        if (coinScript == null)
        {
            coinScript = obj.AddComponent<FallingCoin>();
        }
        coinScript.coinName = chosen.label;
        coinScript.value = chosen.value;
        coinScript.SetFallSpeed(fallSpeed);
    }

    private CoinEntry PickCoinByRate()
    {
        float totalRate = 0f;
        for (int i = 0; i < coins.Length; i++)
        {
            if (coins[i].prefab != null && coins[i].rate > 0f)
            {
                totalRate += coins[i].rate;
            }
        }

        if (totalRate <= 0f)
        {
            return coins[0];
        }

        float roll = Random.Range(0f, totalRate);
        float cumulative = 0f;
        for (int i = 0; i < coins.Length; i++)
        {
            if (coins[i].prefab == null || coins[i].rate <= 0f) continue;
            cumulative += coins[i].rate;
            if (roll <= cumulative)
            {
                return coins[i];
            }
        }

        return coins[0];
    }
}