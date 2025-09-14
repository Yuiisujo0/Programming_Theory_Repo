using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class ScoreManager : MonoBehaviour
{
    // ENCAPSULATION: singleton instance provides controlled global access
    public static ScoreManager instance;

    // ENCAPSULATION: these fields are kept private to the class logic
    public int score = 0;
    public int lives = 3;

    public Text scoreText;
    public Text livesText;
    public Text highScoreText;

    public GameObject gameOverPanel; 

    private bool isGameOver = false; // ENCAPSULATION: internal state hidden from other classes

    void Awake()
    {
        // ENCAPSULATION: ensures only one ScoreManager exists
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (highScoreText != null)
        {
            int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);
            highScoreText.text = "High Score: " + savedHighScore;
        }
    }

    // ABSTRACTION: higher-level method to increase score without exposing UI details
    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateUI();

        int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score >= savedHighScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();

            if (highScoreText != null)
                highScoreText.text = "High Score: " + score;
        }
    }

    // ABSTRACTION: higher-level method to decrease lives and handle game over
    public void LoseLife(int amount)
    {
        if (isGameOver) return;
        lives -= amount;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    // ABSTRACTION: hides the details of how UI is updated
    private void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (livesText != null) livesText.text = "Lives: " + lives;
    }

    // ABSTRACTION: encapsulates all steps to end the game
    private void GameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over!");
        Time.timeScale = 0f; 

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    // ABSTRACTION: provides a single method to restart the game
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
