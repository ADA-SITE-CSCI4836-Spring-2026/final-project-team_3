using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [Header("Timer")]
    public TextMeshProUGUI timerText;

    [Header("Boss Health")]
    public Slider bossHealthBar;
    public TextMeshProUGUI bossHealthText;

    void Awake()
    {
        Instance = this;
    }

    public void UpdateTimer(float timeRemaining)
    {
        if (timerText == null) return;
        int seconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = "TIME: " + seconds + "s";
        timerText.color = seconds <= 10 ? Color.red : Color.white;
    }

    public void UpdateBossHealth(float current, float max)
    {
        if (bossHealthBar != null)
            bossHealthBar.value = current / max;

        if (bossHealthText != null)
            bossHealthText.text = "BOSS  " + Mathf.CeilToInt(current) + " / " + Mathf.CeilToInt(max);
    }
}