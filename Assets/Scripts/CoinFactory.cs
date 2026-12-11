using UnityEngine;

/// <summary>
/// 產生器（Factory）：每隔 interval 秒，在畫面上方、由左到右的隨機位置產生一枚錢幣。
/// 金幣 / 銀幣 / 銅幣的出現機率由 goldRate、silverRate 決定，其餘為銅幣。
/// 參數皆可在 Inspector 調整（Interval / Speed / Rate）。
/// </summary>
public class CoinFactory : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject goldPrefab;    // 1000 元
    public GameObject silverPrefab;  // 100 元
    public GameObject copperPrefab;  // 10 元

    [Header("可調參數")]
    [Tooltip("產生間隔（秒）")]
    public float interval = 0.6f;
    [Tooltip("掉落速度（單位/秒）")]
    public float speed = 5f;
    [Range(0f, 1f), Tooltip("金幣出現機率")]
    public float goldRate = 0.10f;
    [Range(0f, 1f), Tooltip("銀幣出現機率（銅幣 = 1 - 金幣 - 銀幣）")]
    public float silverRate = 0.30f;

    [Header("生成位置")]
    public float spawnHeight = 10.5f;   // 畫面上緣之外
    [Tooltip("左右隨機範圍：-xRange ~ +xRange")]
    public float xRange = 8f;

    [HideInInspector] public bool running;

    float timer;

    void Update()
    {
        if (!running) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer -= interval;
            Spawn();
        }
    }

    void Spawn()
    {
        float r = Random.value;
        GameObject prefab;
        if (r < goldRate) prefab = goldPrefab;
        else if (r < goldRate + silverRate) prefab = silverPrefab;
        else prefab = copperPrefab;
        if (prefab == null) return;

        Vector3 pos = new Vector3(Random.Range(-xRange, xRange), spawnHeight, 0f);
        GameObject go = Instantiate(prefab, pos, Quaternion.identity);

        CoinItem coin = go.GetComponent<CoinItem>();
        if (coin != null)
            coin.speed = speed * Random.Range(0.9f, 1.2f);  // 每枚速度略有差異
    }
}
