
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Score System")]
    public int score = 0;
    public TextMeshProUGUI scoreText;

    [Header("Health System")]
    public int health = 3;               // Starting health
    public int maxHealth = 5;
    public GameObject heartPrefab;
    public Transform heartsContainer;
    private List<GameObject> heartIcons = new List<GameObject>();

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    [HideInInspector]
    public bool isGameOver = false;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // Force starting health before creating hearts
        health = 3;

        // Hide Game Over panel at start
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        CreateHearts();
        UpdateHealthUI();
        UpdateScoreUI();
    }

    // -------------------- Score --------------------
    public void AddScore(int points)
    {
        if (isGameOver) return;

        score += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    // -------------------- Health --------------------
    void CreateHearts()
    {
        for (int i = 0; i < maxHealth; i++)
        {
            GameObject heart = Instantiate(heartPrefab, heartsContainer);
            heartIcons.Add(heart);
        }
    }

    public void UpdateHealthUI()
    {
        for (int i = 0; i < heartIcons.Count; i++)
        {
            Image img = heartIcons[i].GetComponent<Image>();
            if (img != null)
                img.color = (i < health) ? Color.white : new Color(1, 1, 1, 0.2f);
        }
    }

    public void GainHealth()
    {
        if (isGameOver) return;

        health = Mathf.Min(health + 1, maxHealth);
        UpdateHealthUI();
    }

    [System.Obsolete]
    public void LoseHealth()
    {
        if (isGameOver) return;

        health--;
        UpdateHealthUI();

        if (health <= 0)
        {
            health = 0;
            GameOver();
        }
    }

    // -------------------- Game Over --------------------
    [System.Obsolete]
    void GameOver()
    {
        isGameOver = true;

        // Stop balloon spawning
        BalloonSpawner spawner = FindObjectOfType<BalloonSpawner>();
        if (spawner != null)
            spawner.enabled = false;

        // Destroy remaining balloons
        foreach (var balloon in GameObject.FindGameObjectsWithTag("Balloon"))
            Destroy(balloon);

        // ✅ Show Game Over UI and final score only now
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + score;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
