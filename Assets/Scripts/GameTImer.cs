public class GameTimer
{
    public float TimeLeft { get; private set; }
    public bool IsFinished => TimeLeft <= 0f;

    public GameTimer(float startTime)
    {
        TimeLeft = startTime;
    }

    public void Tick(float deltaTime)
    {
        if (IsFinished) return;

        TimeLeft -= deltaTime;
        if (TimeLeft < 0f) TimeLeft = 0f;
    }
}