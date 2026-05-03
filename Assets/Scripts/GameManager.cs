using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int currentLoop = 1;

    [Header("Timer")]
    public float timeLimit = 60f;
    private float timeRemaining;
    private bool timerRunning = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        timeRemaining = timeLimit;
        timerRunning = true;
    }

    void Start()
    {
        timeRemaining = timeLimit;
        timerRunning = true;
    }

    void Update()
    {
        if (!timerRunning) return;

        timeRemaining -= Time.deltaTime;

        if (HUDManager.Instance != null)
            HUDManager.Instance.UpdateTimer(timeRemaining);

        if (timeRemaining <= 0f)
        {
            timerRunning = false;
            OnPlayerDied();
        }
    }

    public void OnPlayerDied()
    {
        timerRunning = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(3); // LossScene
    }

    public void OnBossDefeated()
    {
        timerRunning = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(2); // WinScene
    }
}