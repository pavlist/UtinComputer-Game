using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameState : MonoBehaviour
{
    public enum State { Playing, Won, Lost }
    public static GameState I;

    public GameObject gameOverPanel;   // загальна панель з кнопками
    public GameObject winRoot;         // текст/контент перемоги
    public GameObject loseRoot;        // текст/контент поразки
    public Button restartButton;
    public Button quitButton;

    public State Current { get; private set; } = State.Playing;

    void Awake()
    {
        if (I && I != this) { Destroy(gameObject); return; }
        I = this;
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winRoot)  winRoot.SetActive(false);
        if (loseRoot) loseRoot.SetActive(false);
        if (restartButton) restartButton.onClick.AddListener(Restart);
        if (quitButton)    quitButton.onClick.AddListener(Quit);
    }

    public void Win()
    {
        if (Current != State.Playing) return;
        Current = State.Won;
        Time.timeScale = 0f;
        if (gameOverPanel) gameOverPanel.SetActive(true);
        if (winRoot)  winRoot.SetActive(true);
        if (loseRoot) loseRoot.SetActive(false);
    }

    public void Lose()
    {
        if (Current != State.Playing) return;
        Current = State.Lost;
        Time.timeScale = 0f;
        if (gameOverPanel) gameOverPanel.SetActive(true);
        if (loseRoot) loseRoot.SetActive(true);
        if (winRoot)  winRoot.SetActive(false);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
