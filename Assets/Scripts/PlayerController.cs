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

    int score = 0;             // Player Current Score
    public int winScore;       // Level Max Score
    public GameObject winText; // Reference to Win Text

    private void FixedUpdate()
    {
        xInput = Input.GetAxis("Horizontal");
        yInput = Input.GetAxis("Vertical");

        rb.AddForce(xInput * speed, 0.0f, yInput * speed);

        if (transform.position.y < -5f)
        {
            SceneManager.LoadScene("Level_1");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "coin")
        {
            score++;
            other.gameObject.SetActive(false);
            // Destroy(other.gameObject);
        }
        if (score >= winScore)
        {
            winText.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}
