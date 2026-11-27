using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text st;      // Score Text
    int playerScore;     // Player Score so far
    public Text ht;      // High Score Text
    int highScore;       // High Score so far

    public int Score
    {
        get { return playerScore; }     // int a = Score;
        set { playerScore = value;      // Score = a;
              st.text = "Score: " + playerScore;
            }
    }

    private void Awake()
    {
        highScore = PlayerPrefs.GetInt("HighScore");
        ht.text = "High Score: " + highScore;
    }

    public void saveHighScore()
    {
        if (playerScore > highScore)
        {
            PlayerPrefs.SetInt("HighScore", playerScore);
            ht.text = "High Score: " + playerScore;
        }
    }
}
