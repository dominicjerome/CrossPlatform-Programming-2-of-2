using NUnit.Framework;

public class GameTimerTests
{
    [Test]
    public void Timer_StartsAtGivenTime()
    {
        var timer = new GameTimer(60f);
        Assert.AreEqual(60f, timer.TimeLeft);
    }

    [Test]
    public void Tick_OneSecond_CountsDownByOne() // TC010
    {
        var timer = new GameTimer(60f);
        timer.Tick(1f);
        Assert.AreEqual(59f, timer.TimeLeft, 0.001f);
    }

    [Test]
    public void Tick_SameRateAt30And144Fps() // TC010
    {
        var phone = new GameTimer(60f);
        var pc = new GameTimer(60f);

        for (int i = 0; i < 30; i++) phone.Tick(1f / 30f);
        for (int i = 0; i < 144; i++) pc.Tick(1f / 144f);

        Assert.AreEqual(59f, phone.TimeLeft, 0.01f);
        Assert.AreEqual(59f, pc.TimeLeft, 0.01f);
    }

    [Test]
    public void Tick_NeverGoesBelowZero()
    {
        var timer = new GameTimer(1f);
        timer.Tick(5f);
        Assert.AreEqual(0f, timer.TimeLeft);
        Assert.IsTrue(timer.IsFinished);
    }
}
