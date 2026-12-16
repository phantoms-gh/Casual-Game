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

    void Start()
    {
        clickButton.onClick.AddListener(OnClick);
        upgradeClickButton.onClick.AddListener(upgradeClick);
        upgradeIncomeButton.onClick.AddListener(upgradeIncome);
        upgradeMultiplierButton.onClick.AddListener(upgradeMulti);
        UpdateUI();
    }

    // passive income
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

    // actual click's event
    void OnClick()
    {
        score += clickPower * multiplier;
        UpdateUI();
    }

    // upgrading click's power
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

    // upgrading passive income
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

    // upgrading multiplier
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
        statsText.text = $"Score per click: {clickPower},\nPassive income: {passiveIncome}/second,\nMultiplier: x{multiplier}.";
        upgradeClickText.text = $"Click's power +1: ({clickCost})";
        upgradeIncomeText.text = $"Passive income +1/s: ({incomeCost})";
        upgradeMultiText.text = $"+x2 Multiplier: ({multiCost})";
    }
}