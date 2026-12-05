using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MenuMusicManager : MonoBehaviour
{
    public static MenuMusicManager Instance { get; private set; }

    [Header("Music Settings")]
    public AudioClip menuMusic;

    [Range(0f, 1f)]
    public float volume = 0.3f;

    [Header("Menu Scenes")]
    public string[] menuScenes =
    {
        "MainMenu",
        "LevelSelect",
        "Credits",
        "Instructions"
    };

    private AudioSource audioSource;

    void Awake()
    {
        // Prevent duplicate music managers.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        audioSource.clip = menuMusic;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        UpdateMusic(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateMusic(scene.name);
    }

    private void UpdateMusic(string sceneName)
    {
        bool isMenuScene = System.Array.Exists(menuScenes,menu => menu == sceneName);

        if (isMenuScene)
        {
            // Continue playing without restarting.
            if (!audioSource.isPlaying && menuMusic != null)
            {
                audioSource.Play();
            }
        }
        else
        {
            // Stop menu music when entering a level.
            audioSource.Stop();
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (Instance == this)
        {
            Instance = null;
        }
    }
}