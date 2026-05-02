using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int currentLoop = 1;
    private int destroyedCrystals = 0;
    private int totalCrystals = 4;
    public bool crystalsCleared = false;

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
        destroyedCrystals = 0;
        crystalsCleared = false;
    }

    public void OnCrystalDestroyed()
    {
        destroyedCrystals++;
        if (destroyedCrystals >= totalCrystals)
            crystalsCleared = true;
    }

    public void OnPlayerDied()
    {
        currentLoop++;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnBossDefeated()
    {
        SceneManager.LoadScene("WinScene");
    }
}