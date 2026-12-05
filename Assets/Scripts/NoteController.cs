using UnityEngine;

public class NoteController : MonoBehaviour
{
    public GameController gc;
    public HitConfirm hitConfirm;

    public float targetBeat;
    public float duration;
    public float unitsPerBeat = 1f;
    public float hitZoneX;

    public int lane;

    public bool isHolding = false;
    public bool isJudged = false;

    public Transform holdBody;
    public Transform holdTail;

    public bool IsHoldNote => duration > 0f;

    public float EndBeat => targetBeat + duration;

    void Update()
    {
        if (gc == null || isJudged || !gc.IsPlaying || PauseMenu.IsPaused || LevelCompletion.IsComplete)
        return;

        float currentBeat = gc.GetCurrentBeat();

        float headX = hitZoneX + (targetBeat - currentBeat) * unitsPerBeat;

        float tailX = hitZoneX + (EndBeat - currentBeat) * unitsPerBeat;

        // Keep the head at the hit zone while holding.
        if (isHolding)
        {
            headX = hitZoneX;
        }

        transform.position = new Vector3(headX,transform.position.y,transform.position.z);

        UpdateHoldVisuals(headX, tailX);

        float missWindow = hitConfirm != null ? hitConfirm.okayWindow: 0.5f;

    if (!isHolding && currentBeat > targetBeat + missWindow)
    {
        isJudged = true;

        if (hitConfirm != null)
        {
            hitConfirm.RegisterMiss();
        }

        Destroy(gameObject);
    }

        
    }

    void UpdateHoldVisuals(float headX, float tailX)
    {
        float length = Mathf.Max(0f, tailX - headX);

        if (holdBody != null)
        {
            holdBody.gameObject.SetActive(IsHoldNote);

            SpriteRenderer bodyRenderer = holdBody.GetComponent<SpriteRenderer>();

            if (IsHoldNote && bodyRenderer != null &&bodyRenderer.sprite != null)
            {
                float spriteWidth = bodyRenderer.sprite.bounds.size.x;

                float parentScale = Mathf.Abs(holdBody.parent.lossyScale.x);

                holdBody.localScale = new Vector3(length / (spriteWidth * parentScale),holdBody.localScale.y,holdBody.localScale.z);

                holdBody.position = new Vector3(headX + length / 2f,transform.position.y,transform.position.z);
            }
        }

        if (holdTail != null)
        {
            holdTail.gameObject.SetActive(IsHoldNote);

            holdTail.position = new Vector3(Mathf.Max(headX, tailX),transform.position.y,transform.position.z);
        }

    }
}
