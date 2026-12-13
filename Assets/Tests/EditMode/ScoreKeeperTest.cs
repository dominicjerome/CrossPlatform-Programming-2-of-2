using NUnit.Framework;

public class ScoreKeeperTests
{
    [Test]
    public void Score_StartsAtZero()
    {
        var keeper = new ScoreKeeper();
        Assert.AreEqual(0, keeper.Score);
    }

    [Test]
    public void Collect_IncreasesScoreByOne() // TC008
    {
        var keeper = new ScoreKeeper();
        keeper.Collect();
        Assert.AreEqual(1, keeper.Score);
    }

    [Test]
    public void Collect_ThreeTimes_ScoreIsThree()
    {
        var keeper = new ScoreKeeper();
        keeper.Collect();
        keeper.Collect();
        keeper.Collect();
        Assert.AreEqual(3, keeper.Score);
    }
}