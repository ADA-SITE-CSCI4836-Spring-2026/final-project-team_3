using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    void Start()
    {
        // Create canvas
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        gameObject.AddComponent<CanvasScaler>();

        // Horizontal line
        CreateLine(new Vector2(20, 2));
        // Vertical line
        CreateLine(new Vector2(2, 20));
    }

    void CreateLine(Vector2 size)
    {
        GameObject line = new GameObject("CrosshairLine");
        line.transform.SetParent(transform);
        Image img = line.AddComponent<Image>();
        img.color = Color.green;
        RectTransform rt = img.rectTransform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = Vector2.zero;
    }
}