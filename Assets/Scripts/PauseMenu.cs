using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuPanel;
    public AudioSource musicSource;

     public TMP_Text countdownText;
    public int countdownSeconds = 3;

    public static bool IsPaused { get; private set; }
    private bool isCountingDown = false;

    void Awake()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        pauseMenuPanel.SetActive(false);
        countdownText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (LevelCompletion.IsComplete)
            return;
        
        if (Keyboard.current == null)
            return;

        if (isCountingDown)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
        {
            if (IsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        if (IsPaused || isCountingDown|| LevelCompletion.IsComplete)
            return;
        
        IsPaused = true;

        musicSource.Pause();

        Time.timeScale = 0f;

        pauseMenuPanel.SetActive(true);
    }

    public void Resume()
    {
        if (!IsPaused || isCountingDown)
            return;

        StartCoroutine(ResumeCountdown());
    }

    private IEnumerator ResumeCountdown()
    {
        isCountingDown = true;

        // Hide the pause menu.
        pauseMenuPanel.SetActive(false);

        // Display the countdown.
        countdownText.gameObject.SetActive(true);

        for (int i = countdownSeconds; i > 0; i--)
        {
            countdownText.text = i.ToString();

            yield return new WaitForSecondsRealtime(1f);
        }

        // Hide the countdown.
        countdownText.gameObject.SetActive(false);

        // Resume gameplay and music.
        Time.timeScale = 1f;

        musicSource.UnPause();

        IsPaused = false;
        isCountingDown = false;
    }

    public void RestartLevel()
    {
        ResetPauseState();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LevelSelect()
    {
        ResetPauseState();

        SceneManager.LoadScene("LevelSelect");
    }

    public void MainMenu()
    {
        ResetPauseState();

        SceneManager.LoadScene("MainMenu");
    }

    private void ResetPauseState()
    {
        LevelCompletion.IsLeavingLevel = true;

        StopAllCoroutines();

        Time.timeScale = 1f;
        IsPaused = false;
        isCountingDown = false;

        musicSource.Stop();
    }
}