using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 掉落的錢幣（金幣 1000 元、銀幣 100 元、銅幣 10 元）：
/// 由上往下掉落，掉出畫面（低於 killY）自動 Destroy。
/// 被角色接住的處理在 PlayerController.OnTriggerEnter。
/// </summary>
public class CoinItem : MonoBehaviour
{
    [Tooltip("這枚錢幣的面額")]
    public int value = 10;

    public float speed = 5f;       // 由 CoinFactory 在生成時指定
    public float killY = -1.5f;    // 低於此高度＝掉出畫面（已在地面下方、看不到）
    public float spinSpeed = 180f; // 繞垂直軸旋轉，純視覺效果

    [HideInInspector] public bool collected;

    /// <summary>目前場上所有錢幣，供遊戲結束時一次清除。</summary>
    public static readonly List<CoinItem> Active = new List<CoinItem>();

    void OnEnable()  { Active.Add(this); }
    void OnDisable() { Active.Remove(this); }

    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);

        if (transform.position.y < killY)
            Destroy(gameObject);
    }

    public static void ClearAll()
    {
        for (int i = Active.Count - 1; i >= 0; i--)
            if (Active[i] != null) Destroy(Active[i].gameObject);
        Active.Clear();
    }
}
