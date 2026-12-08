using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Header("Coin Prefabs")]
    public GameObject goldCoinPrefab;
    public GameObject silverCoinPrefab;
    public GameObject bronzeCoinPrefab;

    [Header("Spawn Parameters (Interval / Speed / Rate)")]
    [Tooltip("每隔幾秒產生一個掉落物")]
    public float spawnInterval = 0.8f;

    [Tooltip("掉落物基礎下落速度")]
    public float fallSpeed = 5.0f;

    [Tooltip("金幣(1000) 生成機率權重")]
    [Range(0f, 100f)]
    public float goldRate = 10f;

    [Tooltip("銀幣(100) 生成機率權重")]
    [Range(0f, 100f)]
    public float silverRate = 30f;

    [Tooltip("銅幣(10) 生成機率權重")]
    [Range(0f, 100f)]
    public float bronzeRate = 60f;

    [Header("Spawn Area")]
    public float minX = -7.0f;
    public float maxX = 7.0f;
    public float spawnY = 9.5f;
    public float spawnZ = 0f;

    private float elapsed = 0f;
    private GameDirector director;

    void Start()
    {
        director = FindFirstObjectByType<GameDirector>();
    }

    void Update()
    {
        if (director != null && director.IsGameOver)
        {
            return;
        }

        if (spawnInterval <= 0f)
        {
            return;
        }

        elapsed += Time.deltaTime;
        if (elapsed >= spawnInterval)
        {
            elapsed -= spawnInterval;
            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        GameObject prefab = SelectPrefabByRate();
        if (prefab == null)
        {
            return;
        }

        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, spawnZ);
        GameObject coinObj = Instantiate(prefab, spawnPos, prefab.transform.rotation);

        CoinController controller = coinObj.GetComponent<CoinController>();
        if (controller != null)
        {
            controller.fallSpeed = fallSpeed;
        }
    }

    private GameObject SelectPrefabByRate()
    {
        float totalRate = goldRate + silverRate + bronzeRate;
        if (totalRate <= 0f)
        {
            return bronzeCoinPrefab;
        }

        float roll = Random.Range(0f, totalRate);
        if (roll < goldRate)
        {
            return goldCoinPrefab;
        }
        if (roll < goldRate + silverRate)
        {
            return silverCoinPrefab;
        }
        return bronzeCoinPrefab;
    }
}
