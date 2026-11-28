using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed = 0;
    public Rigidbody rb;
    float xInput;
    float yInput;

    int score = 0;              // Player Current Score
    public int winScore;        // Level Max Score
    public GameObject winText;  // Reference to Win Text
    int count = 0;              // Number of coins collected in the level
    public GameObject GM;       // Object from Game Manager game object
    GameManager gm;             // Object from GameManager Script
    public GameObject loseText; // Reference to Lose Text

    private void Awake()
    {
        gm = GM.GetComponent<GameManager>();
        score = GameData.levelStartScore;   // Önceki level'dan taşınan skor (Level 1'de 0)
    }

    private void Start()
    {
        gm.Score = score;
    }

    private void FixedUpdate()
    {
        xInput = Input.GetAxis("Horizontal");
        yInput = Input.GetAxis("Vertical");

        rb.AddForce(xInput * speed, 0.0f, yInput * speed);

        if (transform.position.y < -5f)
        {
            gm.saveHighScore();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "coin")
        {
            score++;
            gm.Score = score;
            count++;
            other.gameObject.SetActive(false);
            // Destroy(other.gameObject);
            gm.saveHighScore();
        }
        if (count >= winScore)  // Level completed
        {
            winText.SetActive(true);
            gameObject.SetActive(false);
            GameObject.FindGameObjectWithTag("enemy").SetActive(false);
            gm.LevelCompleted();   // 5 sn sonra sonraki level (skor taşınır)
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
            score--;

            if (score < 0)
            {
                collision.gameObject.SetActive(false);
                gameObject.SetActive(false);
                loseText.SetActive(true);
                gm.GameOver();     // 5 sn sonra Level 1, skor 0
            }
            else
            {
                gm.Score = score;
            }
        }
    }
}
