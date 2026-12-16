using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainScript : MonoBehaviour
{
    // variables setup
    public TMP_Text scoreText;
    public TMP_Text statsText;
    public Button clickButton;
    public Button upgradeClickButton;
    public Button upgradeIncomeButton;
    public Button upgradeMultiplierButton;
    public TMP_Text upgradeClickText;
    public TMP_Text upgradeIncomeText;
    public TMP_Text upgradeMultiText;
    private float score = 0;
    private int clickPower = 1;
    private float passiveIncome = 0;
    private int multiplier = 1;
    private int clickCost = 10;
    private int incomeCost = 25;
    private int multiCost = 100;
    private float incomeTimer = 0;

    // on start
    void Start()
    {
        clickButton.onClick.AddListener(OnClick);
        upgradeClickButton.onClick.AddListener(upgradeClick);
        upgradeIncomeButton.onClick.AddListener(upgradeIncome);
        upgradeMultiplierButton.onClick.AddListener(upgradeMulti);
        UpdateUI();
    }

    // passive
    void Update()
    {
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
    }

    // actual ClickEvent
    void OnClick()
    {
        score += clickPower * multiplier;
        UpdateUI();
    }

    // upgrading a click power
    void upgradeClick()
    {
        if (score >= clickCost)
        {
            score -= clickCost;
            clickPower += 1;
            clickCost = Mathf.RoundToInt(clickCost * 1.5f);
            UpdateUI();
        }
    }

    // upgrading a passive income
    void upgradeIncome()
    {
        if (score >= incomeCost)
        {
            score -= incomeCost;
            passiveIncome += 1;
            incomeCost = Mathf.RoundToInt(incomeCost * 1.6f);
            UpdateUI();
        }
    }

    // upgrading a multiplier
    void upgradeMulti()
    {
        if (score >= multiCost)
        {
            score -= multiCost;
            multiplier *= 2;
            multiCost *= 3;
            UpdateUI();
        }
    }

    // ui upating
    void UpdateUI()
    {
        scoreText.text = "Score: " + Mathf.FloorToInt(score);
        statsText.text = $"Click: {clickPower} | Auto: {passiveIncome}/s | Multi: x{multiplier}";
        upgradeClickText.text = $"Click +1 ({clickCost})";
        upgradeIncomeText.text = $"Auto +1/s ({incomeCost})";
        upgradeMultiText.text = $"x2 Multi ({multiCost})";
    }
}