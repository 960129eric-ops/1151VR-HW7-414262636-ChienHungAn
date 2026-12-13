using UnityEngine;
using UnityEngine.UI;

public class GameDirector : MonoBehaviour
{
    [Header("遊戲與時間設定")]
    public float startTime = 60f;
    public int startMoney = 0;

    [Header("UI 元件（支援舊版 Text）")]
    public Text moneyText;
    public Text timerText;
    public GameObject gameOverPanel; // 選用：時間到想顯示的提示面板

    [Header("要停止的元件")]
    public CoinFactory coinFactory;
    public PlayerController playerController;

    private float remainingTime;
    private int currentMoney;
    private bool isGameOver = false;

    void OnEnable()
    {
        FallingCoin.OnCoinCollected += HandleCoinCollected;
    }

    void OnDisable()
    {
        FallingCoin.OnCoinCollected -= HandleCoinCollected;
    }

    void Start()
    {
        currentMoney = startMoney;
        remainingTime = startTime;
        isGameOver = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateMoneyUI();
        UpdateTimerUI();
    }

    void Update()
    {
        if (isGameOver) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            EndGame();
            return;
        }

        UpdateTimerUI();
    }

    private void HandleCoinCollected(int value)
    {
        if (isGameOver) return;

        currentMoney += value;
        UpdateMoneyUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: {currentMoney}";
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"Timer: {Mathf.CeilToInt(remainingTime)}";
        }
    }

    private void EndGame()
    {
        isGameOver = true;

        if (coinFactory != null)
        {
            coinFactory.isSpawning = false;
        }

        if (playerController != null)
        {
            playerController.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
}