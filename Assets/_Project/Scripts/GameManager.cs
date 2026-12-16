using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Главный по игре: следит за состоянием (играем / пауза / проиграли / победили).
public class GameManager : MonoBehaviour
{
    public enum GameState { Playing, Paused, GameOver, Victory }

    public GameState State { get; private set; } = GameState.Playing;

    [SerializeField] private Health playerHealth;
    [SerializeField] private DayNightCycle dayNight;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private Text gameOverText; // "You survived N nights"
    [SerializeField] private Text victoryText;  // за сколько ночей победили

    private void Start()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        victoryPanel.SetActive(false);
        // Здоровье кончилось — проигрыш. Победа — через ритуал в котле (UpgradeShop вызывает Win).
        playerHealth.OnDied += GameOver;
    }

    private void Update()
    {
        // Esc — пауза или продолжить.
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (State == GameState.Playing) { Pause(); }
            else if (State == GameState.Paused) { Resume(); }
        }
    }

    public void Pause()
    {
        State = GameState.Paused;
        Time.timeScale = 0f; // время остановилось — всё замерло
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        State = GameState.Playing;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    private void GameOver()
    {
        State = GameState.GameOver;
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);

        // Рекорд: сколько ночей продержались. Хранится в PlayerPrefs между запусками.
        int nights = dayNight.DayNumber - 1;
        int best = PlayerPrefs.GetInt("BestNights", 0);
        if (nights > best) { best = nights; PlayerPrefs.SetInt("BestNights", best); }
        gameOverText.text = "You survived " + nights + " nights   (best: " + best + ")";
    }

    // Победа: ритуал снял проклятие.
    public void Win()
    {
        State = GameState.Victory;
        Time.timeScale = 0f;
        victoryPanel.SetActive(true);
        victoryText.text = "The curse is lifted on day " + dayNight.DayNumber;
    }

    // Перезапуск: просто загружаем эту же сцену заново.
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
