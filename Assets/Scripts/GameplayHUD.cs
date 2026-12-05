using UnityEngine;
using TMPro;

public class GameplayHUD : MonoBehaviour
{
    public ScoreManager scoreManager;

    public TMP_Text scoreText;
    public TMP_Text comboText;
    public TMP_Text multiplierText;
    public TMP_Text accuracyText;

    void Update()
    {
        scoreText.text = "Score: " + scoreManager.score.ToString("N0");

        comboText.text = "Combo: " + scoreManager.combo + "x";

        multiplierText.text = "Multiplier: " + scoreManager.CurrentMultiplier.ToString("F2") + "x";

        float accuracy = scoreManager.GetCurrentAccuracy();

        accuracyText.text = "Accuracy: " + accuracy.ToString("F2") + "%";

        if (accuracy < 75f)
            accuracyText.color = Color.red;
        else if (accuracy < 80f)
            accuracyText.color = Color.yellow;
        else
            accuracyText.color = Color.white;
    }
}