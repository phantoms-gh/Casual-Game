using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainScript : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text statsText;
    public Button clickButton;
    public Button upgradeClickButton;
    public Button upgradeIncomeButton;
    public Button upgradeMultiplierButton;
    public Button restartButton;
    public TMP_Text upgradeClickText;
    public TMP_Text upgradeIncomeText;
    public TMP_Text upgradeMultiText;
    public TMP_Text highestScoreText;
    public TMP_Text warningText;
    public Image fadeOverlay;
    public TMP_Text gameOverText;

    private float score = 0;
    private int highScore = 0;
    private int clickPower = 1;
    private float passiveIncome = 0;
    private int multiplier = 1;
    private int clickCost = 10;
    private int incomeCost = 25;
    private int multiCost = 100;
    private float incomeTimer = 0;
    private float idleTimer = 0f;
    private float loseTimer = 0f;
    private float maxIdleTime = 8f;
    private float minIdleTime = 1.5f;
    private int difficultyLevel = 0;
    private int maxDifficultyLevel = 11;
    private bool isWarning = false;
    private bool isGameOver = false;
    



    void Start()
    {
        clickButton.onClick.AddListener(OnClick);
        upgradeClickButton.onClick.AddListener(upgradeClick);
        upgradeIncomeButton.onClick.AddListener(upgradeIncome);
        upgradeMultiplierButton.onClick.AddListener(upgradeMulti);
        restartButton.onClick.AddListener(RestartGame);

        restartButton.gameObject.SetActive(false);

        highScore = PlayerPrefs.GetInt("HighScore", 0);

        warningText.gameObject.SetActive(false);
        fadeOverlay.gameObject.SetActive(false);
        gameOverText.gameObject.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

        // passive income
        if (passiveIncome > 0)
        {
            incomeTimer += Time.deltaTime;
            if (incomeTimer >= 1f)
            {
                incomeTimer -= 1f;
                score += passiveIncome * multiplier;
                UpdateUI();
            }
        }

        // game over's timer
        idleTimer += Time.deltaTime;

        if (idleTimer >= maxIdleTime && !isWarning)
        {
            isWarning = true;
            loseTimer = 3f;
            warningText.gameObject.SetActive(true);
        }

        if (isWarning)
        {
            loseTimer -= Time.deltaTime;
            warningText.text = $"You'll lose your buddy if you won't click on it again in {Mathf.CeilToInt(loseTimer)}...";

            if (loseTimer <= 0f)
            {
                GameOver();
            }
        }
    }
    void IncreaseDifficulty()
    {
        if (difficultyLevel >= maxDifficultyLevel) return;

        difficultyLevel++;
        maxIdleTime = Mathf.Max(minIdleTime, maxIdleTime - 0.75f);
        // 8 > 7.25 > 6.5 > 5.75 > 5 > 4.25 > 3.5 > 2.75 > 2.0 > 1.25
    }

    void ResetIdleTimer()
    {
        idleTimer = 0f;
        isWarning = false;
        warningText.gameObject.SetActive(false);
    }

    void OnClick()
    {
        if (isGameOver) return;
        ResetIdleTimer();
        score += clickPower * multiplier;
        UpdateUI();
    }

    void upgradeClick()
    {
        if (isGameOver) return;
        ResetIdleTimer();
        if (score >= clickCost)
        {
            score -= clickCost;
            clickPower += 1;
            clickCost = Mathf.RoundToInt(clickCost * 1.5f);

            if (clickPower == 10 || clickPower == 15 || clickPower == 20 || clickPower == 30)
                IncreaseDifficulty();

            UpdateUI();
        }
    }

    void upgradeIncome()
    {
        if (isGameOver) return;
        ResetIdleTimer();
        if (score >= incomeCost)
        {
            score -= incomeCost;
            passiveIncome += 1;
            incomeCost = Mathf.RoundToInt(incomeCost * 1.6f);

            if (passiveIncome == 10 || passiveIncome == 15 || passiveIncome == 20|| passiveIncome == 25)
                IncreaseDifficulty();

            UpdateUI();
        }
    }

    void upgradeMulti()
    {
        if (isGameOver) return;
        ResetIdleTimer();
        if (score >= multiCost)
        {
            score -= multiCost;
            multiplier *= 2;
            multiCost *= 3;

            if (multiplier == 8 || multiplier == 16 || multiplier == 32 || multiplier == 64)
                IncreaseDifficulty();

            UpdateUI();
        }
    }

    void GameOver()
    {
        isGameOver = true;
        warningText.gameObject.SetActive(false);
        fadeOverlay.gameObject.SetActive(true);
        gameOverText.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
        gameOverText.text = $"GAME OVER\nYour final score: {Mathf.FloorToInt(score)}";

        if (Mathf.FloorToInt(score) > highScore)
        {
            highScore = Mathf.FloorToInt(score);
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateUI()
    {
        int currentScore = Mathf.FloorToInt(score);

        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        scoreText.text = "Main Score: " + currentScore;
        if (highestScoreText != null)
            highestScoreText.text = $"Your highest record:\n{highScore}";

        statsText.text = $"Score per click: {clickPower},\nPassive income: {passiveIncome}/second,\nMultiplier: x{multiplier}, max idle seconds before game over: {maxIdleTime}.";
        upgradeClickText.text = $"Click's power +1: ({clickCost})";
        upgradeIncomeText.text = $"Passive income +1/s: ({incomeCost})";
        upgradeMultiText.text = $"+x2 Multiplier: ({multiCost})";
    }

}