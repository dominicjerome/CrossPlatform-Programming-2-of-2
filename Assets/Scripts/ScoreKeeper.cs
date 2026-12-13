public class ScoreKeeper
{
    public int Score { get; private set; }

    public void Collect()
    {
        Score++;
    }
}