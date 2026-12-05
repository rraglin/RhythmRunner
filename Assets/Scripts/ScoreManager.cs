using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int score { get; private set; }
    public int combo { get; private set; }
    public int highestCombo { get; private set; }
    public int consecutiveMisses { get; private set; }

    public int perfectCount { get; private set; }
    public int goodCount { get; private set; }
    public int okayCount { get; private set; }
    public int missCount { get; private set; }

    public int totalNotes;

    [Header("Combo Multiplier")]
    [Min(1)]
    public int comboStep = 10;

    [Min(0f)]
    public float multiplierIncrease = 0.05f;

    [Min(1f)]
    public float maxMultiplier = 1.5f;

    public float CurrentMultiplier
    {
        get
        {
            int steps = combo / Mathf.Max(1, comboStep);

            return Mathf.Min(maxMultiplier,1f + steps * multiplierIncrease);
        }
    }

    public enum Judgement
    {
        Perfect,Good,Okay,Miss
    }

    public void RegisterHit(Judgement judgement)
    {
        int basePoints = 0;

        switch (judgement)
        {
            case Judgement.Perfect:
                perfectCount++;
                basePoints = 300;
                break;

            case Judgement.Good:
                goodCount++;
                basePoints = 200;
                break;

            case Judgement.Okay:
                okayCount++;
                basePoints = 100;
                break;

            case Judgement.Miss:
                RegisterMiss();
                return;
        }

        consecutiveMisses = 0;
        combo++;

        highestCombo = Mathf.Max(highestCombo, combo);

        // Apply combo multiplier to earned points.
        score += Mathf.RoundToInt(basePoints * CurrentMultiplier);
    }

    public void RegisterMiss()
    {
        missCount++;
        consecutiveMisses++;
        BreakCombo();
    }

    public void BreakCombo()
    {
        combo = 0;
    }

    public void AddHoldPoints(int points)
    {
        score += Mathf.RoundToInt(points * CurrentMultiplier);
    }

    public float GetAccuracy()
    {
        if (totalNotes == 0)
            return 0f;

        float earnedPoints = perfectCount * 300f + goodCount * 200f + okayCount * 100f;

        float maximumPoints = totalNotes * 300f;

        return (earnedPoints / maximumPoints) * 100f;
    }

    public int GetJudgedNotes()
    {
        return perfectCount + goodCount + okayCount + missCount;
    }

    public float GetCurrentAccuracy()
    {
        int judgedNotes = GetJudgedNotes();

        if (judgedNotes == 0)
            return 100f;

        float earnedPoints = perfectCount * 300f + goodCount * 200f + okayCount * 100f;

        return earnedPoints / (judgedNotes * 300f) * 100f;
    }
    }