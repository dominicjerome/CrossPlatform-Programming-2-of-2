using Screen = UnityEngine.Device.Screen;
using UnityEngine;

// Keeps UI inside the phone's safe area (away from the punch-hole camera)
[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    RectTransform rect;
    Rect lastArea;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        Apply();
    }

    void Update()
    {
        if (Screen.safeArea != lastArea) Apply();
    }

    void Apply()
    {
        lastArea = Screen.safeArea;

        Vector2 min = lastArea.position;
        Vector2 max = lastArea.position + lastArea.size;
        min.x /= Screen.width;
        min.y /= Screen.height;
        max.x /= Screen.width;
        max.y /= Screen.height;

        rect.anchorMin = min;
        rect.anchorMax = max;
    }
}