using UnityEngine;
using TMPro;
using System.Collections;

public class HitFeedback : MonoBehaviour
{
    public TMP_Text feedbackText;

    [Header("Animation Settings")]
    public float displayDuration = 0.75f;
    public float floatDistance = 40f;
    public float startScale = 1.2f;

    [Header("Judgement Colors")]
    public Color perfectColor = new Color(0.29f, 0.87f, 0.5f);
    public Color goodColor = new Color(0.38f, 0.65f, 0.98f);
    public Color okayColor = new Color(0.98f, 0.8f, 0.08f);
    public Color missColor = new Color(0.97f, 0.44f, 0.44f);

    [Header("Position Settings")]
    public Transform hitZone;
    public Camera gameplayCamera;
    public Vector2 positionOffset = new Vector2(0f, 60f);

    private RectTransform parentRect;
    private Canvas canvas;

    private RectTransform rectTransform;
    private Vector2 originalPosition;
    private Vector3 originalScale;

    private Coroutine feedbackCoroutine;

    

    void Awake()
    {
        rectTransform = feedbackText.rectTransform;

        parentRect = rectTransform.parent as RectTransform;
        canvas = feedbackText.GetComponentInParent<Canvas>();

        originalPosition = rectTransform.anchoredPosition;
        originalScale = rectTransform.localScale;

        if (gameplayCamera == null)
        {
            gameplayCamera = Camera.main;
        }

        feedbackText.enabled = false;
    }

    public void ShowFeedback(ScoreManager.Judgement judgement)
    {
        switch (judgement)
        {
            case ScoreManager.Judgement.Perfect:
                ShowText("PERFECT!", perfectColor);
                break;

            case ScoreManager.Judgement.Good:
                ShowText("GOOD!", goodColor);
                break;

            case ScoreManager.Judgement.Okay:
                ShowText("OKAY", okayColor);
                break;

            case ScoreManager.Judgement.Miss:
                ShowText("MISS", missColor);
                break;
        }
    }

    public void ShowHoldComplete()
    {
        ShowText("HOLD COMPLETE!", perfectColor);
    }

    public void ShowText(string message, Color color)
{
    if (feedbackCoroutine != null)
    {
        StopCoroutine(feedbackCoroutine);
    }

    UpdateFeedbackPosition();

    feedbackCoroutine = StartCoroutine(AnimateFeedback(message, color));
}

    private IEnumerator AnimateFeedback(
        string message, Color color)
    {
        feedbackText.enabled = true;
        feedbackText.text = message;
        feedbackText.color = color;

        rectTransform.anchoredPosition = originalPosition;

        rectTransform.localScale = originalScale * startScale;

        float elapsed = 0f;

        while (elapsed < displayDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / displayDuration);

            // Float upward.
            rectTransform.anchoredPosition = originalPosition + Vector2.up * floatDistance * progress;

            // Shrink back to normal size.
            rectTransform.localScale = Vector3.Lerp(originalScale * startScale,originalScale,progress);

            // Fade during the second half.
            color.a = 1f - Mathf.InverseLerp(0.5f, 1f, progress);

            feedbackText.color = color;

            yield return null;
        }

        feedbackText.enabled = false;

        rectTransform.anchoredPosition = originalPosition;
        rectTransform.localScale = originalScale;

        feedbackCoroutine = null;
    }

    private void UpdateFeedbackPosition()
    {
        if (hitZone == null || gameplayCamera == null || parentRect == null || canvas == null)
            return;

        Vector2 screenPosition =
            gameplayCamera.WorldToScreenPoint(hitZone.position);

        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect,screenPosition,uiCamera,out Vector2 localPosition))
        {
            originalPosition = localPosition + positionOffset;
        }
    }
}