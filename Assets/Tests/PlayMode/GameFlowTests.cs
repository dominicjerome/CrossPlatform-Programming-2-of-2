using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class GameFlowTests
{
    [TearDown]
    public void TearDown()
    {
        Time.timeScale = 1f;
    }

    [UnityTest]
    public IEnumerator MainMenu_HasPlayAndQuitButtons() // TC002
    {
        yield return SceneManager.LoadSceneAsync("MainMenu");

        Assert.IsNotNull(GameObject.Find("PlayButton"));
        Assert.IsNotNull(GameObject.Find("QuitButton"));
    }

    [UnityTest]
    public IEnumerator Play_LoadsGameScene() // TC003
    {
        yield return SceneManager.LoadSceneAsync("MainMenu");

        Object.FindAnyObjectByType<MainMenu>().Play();
        yield return null;
        yield return null;

        Assert.AreEqual("Game", SceneManager.GetActiveScene().name);
        Assert.IsNotNull(Object.FindAnyObjectByType<PlayerController>());
    }

    [UnityTest]
    public IEnumerator Restart_ResetsScoreAndTimer() // TC013
    {
        yield return SceneManager.LoadSceneAsync("Game");
        var gm = Object.FindAnyObjectByType<GameManager>();

        gm.CollectItem();
        yield return new WaitForSeconds(1f);
        gm.Restart();
        yield return null;
        yield return null;

        var fresh = Object.FindAnyObjectByType<GameManager>();
        Assert.AreEqual(0, fresh.Score);
        Assert.AreEqual(fresh.RoundTime, fresh.TimeLeft, 0.2f);
    }

    [UnityTest]
    public IEnumerator MainMenuButton_ReturnsToMenu() // TC014
    {
        yield return SceneManager.LoadSceneAsync("Game");

        Object.FindAnyObjectByType<GameManager>().GoToMainMenu();
        yield return null;
        yield return null;

        Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
    }

    [UnityTest]
    public IEnumerator Pause_FreezesTimer() // TC015
    {
        yield return SceneManager.LoadSceneAsync("Game");
        var gm = Object.FindAnyObjectByType<GameManager>();

        gm.Pause();
        float before = gm.TimeLeft;
        yield return new WaitForSecondsRealtime(0.5f);

        Assert.AreEqual(GameState.Paused, gm.State);
        Assert.AreEqual(0f, Time.timeScale);
        Assert.AreEqual(before, gm.TimeLeft);
    }

    [UnityTest]
    public IEnumerator Resume_ContinuesFromSameState() // TC016
    {
        yield return SceneManager.LoadSceneAsync("Game");
        var gm = Object.FindAnyObjectByType<GameManager>();

        gm.Pause();
        float time = gm.TimeLeft;
        int score = gm.Score;
        gm.Resume();

        Assert.AreEqual(GameState.Playing, gm.State);
        Assert.AreEqual(1f, Time.timeScale);
        Assert.AreEqual(time, gm.TimeLeft);
        Assert.AreEqual(score, gm.Score);
    }
}
