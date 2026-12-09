using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GameUIController : MonoBehaviour
{
    [Header("Model")]
    [SerializeField] private GameSession session;
    [SerializeField] private PlayerInput playerInput;

    [Header("HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Slider healthSlider;

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private GameObject resumeButton;
    [SerializeField] private GameObject restartButton;

    private bool paused;

    private void OnEnable()
    {
        session.ScoreChanged += UpdateScore;
        session.HealthChanged += UpdateHealth;
        session.TimeChanged += UpdateTime;
        session.Finished += ShowResult;
    }

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (endPanel != null) endPanel.SetActive(false);
        Time.timeScale = 1f;
        session.PublishState();
    }

    private void OnDisable()
    {
        session.ScoreChanged -= UpdateScore;
        session.HealthChanged -= UpdateHealth;
        session.TimeChanged -= UpdateTime;
        session.Finished -= ShowResult;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (session.IsFinished) return;

            paused = !paused;
            pausePanel.SetActive(paused);

            Time.timeScale = paused ? 0f : 1f;
            playerInput.SwitchCurrentActionMap(paused ? "UI" : "Gameplay");

            Cursor.visible = paused;
            Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;

            if (paused && resumeButton != null)
                EventSystem.current.SetSelectedGameObject(resumeButton);
        }
    }

    public void ResumeGame()
    {
        paused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        playerInput.SwitchCurrentActionMap("Gameplay");
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Lab08_MainMenu");
    }

    private void SetPaused(bool value)
    {
        paused = value;
        pausePanel.SetActive(value);
        Time.timeScale = value ? 0f : 1f;

        playerInput.SwitchCurrentActionMap(value ? "UI" : "Gameplay");

        Cursor.visible = value;
        Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;

        if (value && resumeButton != null)
            EventSystem.current.SetSelectedGameObject(resumeButton);
    }

    private void UpdateScore(int value)
    {
        scoreText.text = $"Счёт: {value}";
    }

    private void UpdateHealth(int current, int maximum)
    {
        healthSlider.maxValue = maximum;
        healthSlider.value = current;
        healthText.text = $"{current} / {maximum}";
    }

    private void UpdateTime(float seconds)
    {
        int total = Mathf.CeilToInt(seconds);
        timerText.text = $"{total / 60:00}:{total % 60:00}";
    }

    private void ShowResult(bool victory, int score)
    {
        paused = false;
        pausePanel.SetActive(false);
        endPanel.SetActive(true);
        resultTitle.text = victory ? "Победа" : "Поражение";
        finalScoreText.text = $"Итоговый счёт: {score}";
        Time.timeScale = 0f;
        playerInput.SwitchCurrentActionMap("UI");

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (restartButton != null)
            EventSystem.current.SetSelectedGameObject(restartButton);
    }
}