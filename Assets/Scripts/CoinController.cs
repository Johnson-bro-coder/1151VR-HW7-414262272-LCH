using UnityEngine;

public class CoinController : MonoBehaviour
{
    [Header("Coin Settings")]
    public string coinName = "Coin";
    public int value = 10;
    public float fallSpeed = 5.0f;
    public float rotateSpeed = 120f;
    public float destroyY = -2.0f;

    [Header("Collision Settings")]
    public float coinRadius = 0.55f;

    private PlayerController player;
    private GameDirector director;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        director = FindFirstObjectByType<GameDirector>();
    }

    void Update()
    {
        if (director != null && director.IsGameOver)
        {
            return;
        }

        // 不使用 Physics，每幀等速向下掉落並自轉
        transform.Translate(0f, -fallSpeed * Time.deltaTime, 0f, Space.World);
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);

        // 掉出畫面自動 Destroy
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
            return;
        }

        // 球形距離碰撞偵測
        if (player != null)
        {
            Vector3 p1 = transform.position;
            Vector3 p2 = player.transform.position;
            float distance = (p1 - p2).magnitude;

            if (distance < coinRadius + player.catchRadius)
            {
                player.CatchCoin(value);
                Destroy(gameObject);
            }
        }
    }
}
