using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState { Playing, Paused, Won, Lost }

public class GameManager : MonoBehaviour
{
    [SerializeField] float roundTime = 60f;
    [SerializeField] PlayerController player;
    [SerializeField] UIManager ui;

    ScoreKeeper score;
    GameTimer timer;
    int totalItems;

    public GameState State { get; private set; }
    public int Score => score.Score;
    public float TimeLeft => timer.TimeLeft;
    public float RoundTime => roundTime;

    void Awake()
    {
        Time.timeScale = 1f;
        Application.targetFrameRate = 60;
        score = new ScoreKeeper();
        timer = new GameTimer(roundTime);
        State = GameState.Playing;
    }

    void Start()
    {
        totalItems = FindObjectsByType<Collectible>(FindObjectsSortMode.None).Length;
        ui.ShowScore(Score, totalItems);
        ui.ShowTime(TimeLeft);
    }

    void Update()
    {
        // Esc on PC. On Android the Input System reports the Back button as Esc too.
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (State == GameState.Playing) Pause();
            else if (State == GameState.Paused) Resume();
        }

        if (State != GameState.Playing) return;

        timer.Tick(Time.deltaTime);
        ui.ShowTime(TimeLeft);

        if (timer.IsFinished) EndRound(GameState.Lost);
    }

    public void CollectItem()
    {
        if (State != GameState.Playing) return;

        score.Collect();
        ui.ShowScore(Score, totalItems);

        if (Score >= totalItems) EndRound(GameState.Won);
    }

    void EndRound(GameState result)
    {
        State = result;
        player.SetCanMove(false);
        ui.ShowEndScreen(result == GameState.Won, Score, TimeLeft);
    }

    public void Pause()
    {
        if (State != GameState.Playing) return;

        State = GameState.Paused;
        Time.timeScale = 0f;
        ui.ShowPause(true);
    }

    public void Resume()
    {
        if (State != GameState.Paused) return;

        State = GameState.Playing;
        Time.timeScale = 1f;
        ui.ShowPause(false);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // Mobile: app minimised or a call comes in
    void OnApplicationPause(bool paused)
    {
        if (paused) Pause();
    }

    // PC: alt-tab out of the window (skipped in the Editor so tests aren't interrupted)
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && !Application.isEditor) Pause();
    }
}
