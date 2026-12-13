using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject quitConfirmPanel;

    void Start()
    {
        Time.timeScale = 1f;
        quitConfirmPanel.SetActive(false);
    }

    void Update()
    {
        // Esc on PC, Back button on Android
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            quitConfirmPanel.SetActive(!quitConfirmPanel.activeSelf);
        }
    }

    public void Play()
    {
        SceneManager.LoadScene("Game");
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void CancelQuit()
    {
        quitConfirmPanel.SetActive(false);
    }
}
