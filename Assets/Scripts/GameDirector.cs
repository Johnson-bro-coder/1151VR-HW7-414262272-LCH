using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameDirector : MonoBehaviour
{
    [Header("Game Settings")]
    public float gameDuration = 60f;

    [Header("UI References")]
    public Text moneyText;
    public Text timerText;
    public GameObject gameOverPanel;
    public Text finalMoneyText;

    public bool IsGameOver { get; private set; }
    public int Money { get; private set; }

    private float remainingTime;

    void Start()
    {
        Time.timeScale = 1f;
        IsGameOver = false;
        Money = 0;
        remainingTime = gameDuration;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateMoneyUI();
        UpdateTimerUI();
    }

    void Update()
    {
        if (IsGameOver)
        {
            return;
        }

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

    public void AddMoney(int amount)
    {
        if (IsGameOver)
        {
            return;
        }

        Money += amount;
        UpdateMoneyUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: ${Money:N0}";
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"Time: {remainingTime:F1}s";
        }
    }

    private void EndGame()
    {
        IsGameOver = true;
        Time.timeScale = 0f;

        if (finalMoneyText != null)
        {
            finalMoneyText.text = $"Final Money: ${Money:N0}";
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
