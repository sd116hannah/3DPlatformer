using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int score = 0;
    public int maxScore = 15;

    public TextMeshProUGUI scoreText;
    
    public Health playerHealth;
    public TextMeshProUGUI healthText;

    public AK.Wwise.RTPC Score;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Coins: " + score.ToString() + " / " + maxScore;
        if (score >= maxScore) OpenSceneWon();

        healthText.text = "Health: " + playerHealth.currentHealth.ToString() + " / " + playerHealth.maxHealth.ToString();
    }

    public void AddScore()
    {
        score++; // score = score + 1
        Score.SetGlobalValue(score);
    }

    public void OpenSceneLose()
    {
        AkSoundEngine.StopAll();
        SceneManager.LoadScene("GameOver");
    }

    public void OpenSceneWon()
    {
        AkSoundEngine.StopAll();
        SceneManager.LoadScene("GameWon");
    }

    public void Reset()
    {
        AkSoundEngine.StopAll();
        SceneManager.LoadScene("MainMenu");
    }
}

