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
    }
}