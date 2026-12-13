using TMPro;
using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    [SerializeField] TMP_Text text;

    float elapsed;
    int frames;

    void Update()
    {
        frames++;
        elapsed += Time.unscaledDeltaTime;

        if (elapsed >= 0.5f)
        {
            text.text = $"{Mathf.RoundToInt(frames / elapsed)} FPS";
            frames = 0;
            elapsed = 0f;
        }
    }
}
