using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 導演（Director）：
/// - 倒數計時並更新 UI（Money / Time）
/// - 接收角色的 Caught 事件，累加所持金錢並播放音效
/// - 時間結束後停止遊戲、清除場上錢幣、顯示結算，按 R / 點擊重新開始
/// </summary>
public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance { get; private set; }

    [Header("遊戲設定")]
    public float gameTime = 60f;

    [Header("UI")]
    public Text moneyText;
    public Text timerText;
    public Text gameOverText;

    [Header("音效")]
    public AudioSource sfx;

    [Header("產生器")]
    public CoinFactory factory;

    public bool IsOver { get; private set; }
    public int Money { get; private set; }

    float timeLeft;
    float overAt;
    int goldCount, silverCount, copperCount;

    void Awake() { Instance = this; }

    void OnEnable()  { PlayerController.Caught += OnCaught; }
    void OnDisable() { PlayerController.Caught -= OnCaught; }

    void Start()
    {
        timeLeft = gameTime;
        Money = 0;
        IsOver = false;
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        if (factory != null) factory.running = true;
        RefreshUI();
    }

    void Update()
    {
        if (IsOver)
        {
            // 結束後 0.6 秒才接受重新開始，避免剛好的點擊直接跳過結算畫面
            if (Time.unscaledTime - overAt > 0.6f && PointerInput.RestartPressed())
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame();
        }
        RefreshUI();
    }

    void OnCaught(CoinItem coin)
    {
        if (IsOver) return;

        Money += coin.value;
        if (coin.value >= 1000) goldCount++;
        else if (coin.value >= 100) silverCount++;
        else copperCount++;

        if (sfx != null) sfx.PlayOneShot(SoundFx.Coin(coin.value));
        RefreshUI();
    }

    void EndGame()
    {
        IsOver = true;
        overAt = Time.unscaledTime;
        if (factory != null) factory.running = false;
        CoinItem.ClearAll();
        RefreshUI();

        if (gameOverText != null)
        {
            gameOverText.text = "TIME'S UP!\nMoney: $" + Money.ToString("N0")
                + "\nGold x" + goldCount + "   Silver x" + silverCount + "   Copper x" + copperCount
                + "\n\nClick / press R to restart";
            gameOverText.gameObject.SetActive(true);
        }
    }

    void RefreshUI()
    {
        if (moneyText != null) moneyText.text = "Money: $" + Money.ToString("N0");
        if (timerText != null) timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
    }
}
