using UnityEngine;
using UnityEngine.InputSystem;

public class HitConfirm : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;

    private NoteController activeHoldNote;

    private ScoreManager.Judgement holdJudgement;

    public Sprite defaultSprite;
    public Sprite pressedSprite;

    public Key keyToPress = Key.Space;

    public AudioSource audioSource;
    public GameController gc;
    public ScoreManager scoreManager;
    public HitFeedback hitFeedback;

    public int lane;

    public float perfectWindow = 0.1f;
    public float goodWindow = 0.25f;
    public float okayWindow = 0.5f;

    public int holdCompletionPoints = 300;

    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (PauseMenu.IsPaused || LevelCompletion.IsComplete)
        {
            return;
        }

        if (Keyboard.current == null || gc == null || !gc.IsPlaying)
        {
            return;
        }

        var key = Keyboard.current[keyToPress];

        // Update the sprite based on the current key state.
        _spriteRenderer.sprite = key.isPressed ? pressedSprite : defaultSprite;

        if (key.wasPressedThisFrame)
        {
            if (audioSource != null && audioSource.clip != null)
            {
                audioSource.PlayOneShot(audioSource.clip);
            }

            if (activeHoldNote == null)
            {
                CheckHit();
            }
        }

        if (activeHoldNote != null)
        {
            CheckHold(key.isPressed);
        }
    }

    private void CheckHit()
    {
        float currentBeat = gc.GetCurrentBeat();

        NoteController[] notes = FindObjectsByType<NoteController>(FindObjectsSortMode.None);

        NoteController closestNote = null;

        float closestDistance = float.MaxValue;

        foreach (NoteController note in notes)
        {
            if (note.lane != lane || note.hitConfirm != this || note.isHolding || note.isJudged)
            {
                continue;
            }

            float distance = Mathf.Abs(note.targetBeat - currentBeat);

            if (distance <= okayWindow && distance < closestDistance)
            {
                closestDistance = distance;
                closestNote = note;
            }
        }

        if (closestNote == null)
        {
            scoreManager.BreakCombo();

            if (hitFeedback != null)
            {
                hitFeedback.ShowFeedback(
                    ScoreManager.Judgement.Miss
                );
            }

            return;
        }

        ScoreManager.Judgement judgement;

        if (closestDistance <= perfectWindow)
        {
            judgement = ScoreManager.Judgement.Perfect;
        }
        else if (closestDistance <= goodWindow)
        {
            judgement = ScoreManager.Judgement.Good;
        }
        else
        {
            judgement = ScoreManager.Judgement.Okay;
        }

        if (closestNote.IsHoldNote)
        {
            activeHoldNote = closestNote;

            activeHoldNote.isHolding = true;

            holdJudgement = judgement;
        }
        else
        {
            scoreManager.RegisterHit(judgement);

            closestNote.isJudged = true;

            Destroy(closestNote.gameObject);
        }
        if (hitFeedback != null)
        {
            hitFeedback.ShowFeedback(judgement);
        }
    }

    private void CheckHold(bool keyHeld)
    {
        float currentBeat = gc.GetCurrentBeat();

        if (currentBeat >= activeHoldNote.EndBeat)
        {
            CompleteHold();
        }
        else if (!keyHeld)
        {
            FailHold();
        }
    }

    private void CompleteHold()
    {
        scoreManager.RegisterHit(holdJudgement);

        scoreManager.AddHoldPoints(holdCompletionPoints);

        if (hitFeedback != null)
        {
            hitFeedback.ShowHoldComplete();
        }

        activeHoldNote.isJudged = true;

        Destroy(activeHoldNote.gameObject);

        activeHoldNote = null;
    }

    private void FailHold()
    {
        activeHoldNote.isJudged = true;

        Destroy(activeHoldNote.gameObject);

        activeHoldNote = null;

        RegisterMiss();
    }

    public void RegisterMiss()
    {
        scoreManager.RegisterMiss();

        if (hitFeedback != null)
        {
            hitFeedback.ShowFeedback(ScoreManager.Judgement.Miss);
        }
    }
}