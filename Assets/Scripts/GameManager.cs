using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Text st;      // Score Text
    int playerScore;     // Player Score so far
    public Text ht;      // High Score Text
    int highScore;       // High Score so far

    public string nextLevel = "";        // Kazanınca gidilecek sahne ("" ise son level)
    public string firstLevel = "Level_1"; // Game over olunca dönülecek sahne
    public float waitTime = 5f;          // YOU WON / YOU LOSE sonrası bekleme (saniye)

    public int Score
    {
        get { return playerScore; }     // int a = Score;
        set { playerScore = value;      // Score = a;
              st.text = "Score: " + playerScore;
            }
    }

    private void Awake()
    {
        Time.timeScale = 1f;
        highScore = PlayerPrefs.GetInt("HighScore");
        ht.text = "High Score: " + highScore;
    }

    public void saveHighScore()
    {
        if (playerScore > highScore)
        {
            highScore = playerScore;
            PlayerPrefs.SetInt("HighScore", playerScore);
            ht.text = "High Score: " + playerScore;
        }
    }

    // Level tamamlandı: 5 sn bekle, skoru taşıyarak sonraki level'a geç
    public void LevelCompleted()
    {
        saveHighScore();
        if (nextLevel != "")
            StartCoroutine(LoadAfterDelay(nextLevel, playerScore));
    }

    // Game over: 5 sn bekle, Level 1'e skor 0 ile dön
    public void GameOver()
    {
        saveHighScore();
        StartCoroutine(LoadAfterDelay(firstLevel, 0));
    }

    // Pause menüsündeki Restart: bulunduğun level'ı, o level'a girdiğin skorla baştan başlat
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator LoadAfterDelay(string sceneName, int startScore)
    {
        yield return new WaitForSecondsRealtime(waitTime);
        GameData.levelStartScore = startScore;
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
