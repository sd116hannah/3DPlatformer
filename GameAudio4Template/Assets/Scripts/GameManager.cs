using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Canvases")]
    public Canvas PauseMenuCanvas;
    public Canvas HUDCanvas;

    [Header("Pause Menu")]
    public AK.Wwise.RTPC Paused;
    public bool isPaused = false;

    [Header("Player Health")]
    public TextMeshProUGUI healthText;
    public Health playerHealth;

    [Header("Player Score")]
    public TextMeshProUGUI scoreText;
    public AK.Wwise.RTPC Score;

    public int score = 0;
    public int maxScore = 15;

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

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) {
                HidePauseMenu();
            } else {
                ShowPauseMenu();
            }
        }
    }

    public void AddScore()
    {
        score++; // score = score + 1
        Score.SetGlobalValue(score);
    }

    public void ShowPauseMenu()
    {
        isPaused = true;
        PauseMenuCanvas.gameObject.SetActive(true);
        HUDCanvas.gameObject.SetActive(false);
        Paused.SetGlobalValue(0);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void HidePauseMenu()
    {
        isPaused = false;
        PauseMenuCanvas.gameObject.SetActive(false);
        HUDCanvas.gameObject.SetActive(true);
        Paused.SetGlobalValue(1);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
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

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}

