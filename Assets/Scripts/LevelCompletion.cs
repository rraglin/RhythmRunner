using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelCompletion : MonoBehaviour
{
    public GameController gc;
    public AudioSource musicSource;
    public ScoreManager scoreManager;

    [Header("UI Panels")]
    public GameObject resultsPanel;
    public GameObject gameplayHUD;

    [Header("Results Text")]
    public TMP_Text titleText;
    public TMP_Text songNameText;
    public TMP_Text finalScoreText;
    public TMP_Text highestComboText;
    public TMP_Text accuracyText;
    public TMP_Text perfectText;
    public TMP_Text goodText;
    public TMP_Text okayText;
    public TMP_Text missText;

    [Header("Fail Condition")]
    [Range(0f, 100f)]
    public float failThreshold = 70f;

    [Min(1)]
    public int minimumNotesBeforeFail = 10;

    [Min(1)]
    public int maxConsecutiveMisses = 10;

    public static bool IsComplete { get; private set; }
    public static bool IsFailed { get; private set; }
    public static bool IsLeavingLevel { get; set; }

    private bool songStarted = false;

    void Awake()
    {
        IsComplete = false;
        IsFailed = false;
        IsLeavingLevel = false;

        Time.timeScale = 1f;

        resultsPanel.SetActive(false);
        gameplayHUD.SetActive(true);
    }

    void Start()
    {
        scoreManager.totalNotes = gc.beatmap.notes.Count;
    }

    void Update()
{
    if (IsComplete || IsLeavingLevel || PauseMenu.IsPaused)
    {
        return;
    }

    if (musicSource.isPlaying)
        songStarted = true;

    if (!songStarted)
        return;

    // Enable failure conditions after the grace period.
    if (scoreManager.GetJudgedNotes() >= minimumNotesBeforeFail)
    {
        bool accuracyFailed = scoreManager.GetCurrentAccuracy() < failThreshold;

        bool missStreakFailed = scoreManager.consecutiveMisses >= maxConsecutiveMisses;

        if (accuracyFailed || missStreakFailed)
        {
            FailLevel();
            return;
        }
    }

    // Check if the song has naturally finished.
    if (!musicSource.isPlaying)
    {
        CompleteLevel();
    }
}

    public void CompleteLevel()
    {
        if (IsComplete || IsLeavingLevel)
            return;

        IsComplete = true;

        // Count remaining unjudged notes as misses.
        while (scoreManager.GetJudgedNotes() < scoreManager.totalNotes)
        {
            scoreManager.RegisterMiss();
        }

        // Check final accuracy.
        IsFailed = scoreManager.GetJudgedNotes() >= minimumNotesBeforeFail && scoreManager.GetAccuracy() < failThreshold;

        RemoveRemainingNotes();
        ShowResults();
    }

    public void FailLevel()
    {
        if (IsComplete || IsLeavingLevel)
            return;

        IsFailed = true;
        IsComplete = true;

        musicSource.Stop();

        RemoveRemainingNotes();
        ShowResults();
    }

    private void RemoveRemainingNotes()
    {
        NoteController[] remainingNotes = FindObjectsByType<NoteController>(FindObjectsSortMode.None);

        foreach (NoteController note in remainingNotes)
        {
            note.isJudged = true;
            Destroy(note.gameObject);
        }
    }

    private void ShowResults()
    {
        DisplayResults();

        gameplayHUD.SetActive(false);
        resultsPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    private void DisplayResults()
    {
        titleText.text = IsFailed ? "LEVEL FAILED" : "LEVEL COMPLETE";

        titleText.color = IsFailed
            ? Color.red
            : Color.white;

        songNameText.text = gc.beatmap.songName;

        finalScoreText.text = "Score: " + scoreManager.score.ToString("N0");

        highestComboText.text = "Highest Combo: " + scoreManager.highestCombo + "x";

        float accuracy = IsFailed
            ? scoreManager.GetCurrentAccuracy()
            : scoreManager.GetAccuracy();

        accuracyText.text = "Accuracy: " + accuracy.ToString("F2") + "%";

        perfectText.text = "Perfect: " + scoreManager.perfectCount;

        goodText.text = "Good: " + scoreManager.goodCount;

        okayText.text = "Okay: " + scoreManager.okayCount;

        missText.text = "Miss: " + scoreManager.missCount;
    }

    public void RestartLevel()
    {
        ResetLevelState();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LevelSelect()
    {
        ResetLevelState();
        SceneManager.LoadScene("LevelSelect");
    }

    public void MainMenu()
    {
        ResetLevelState();
        SceneManager.LoadScene("MainMenu");
    }

    private void ResetLevelState()
    {
        IsLeavingLevel = true;

        resultsPanel.SetActive(false);

        Time.timeScale = 1f;
        IsComplete = false;
    }
}