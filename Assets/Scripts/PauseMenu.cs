using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuPanel;
    public RectTransform resumeButton;
    public RectTransform quitButton;
    public GameObject darkOverlay;

    private bool isPaused = false;

    void Start()
    {
        pauseMenuPanel.SetActive(false);
        darkOverlay.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }

        if (isPaused && Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Input.mousePosition;

            if (RectTransformUtility.RectangleContainsScreenPoint(resumeButton, mousePos))
            {
                Resume();
            }
            else if (RectTransformUtility.RectangleContainsScreenPoint(quitButton, mousePos))
            {
                QuitToMenu();
            }
        }
    }

    void Resume()
    {
        Time.timeScale = 1f;
        isPaused = false;
        pauseMenuPanel.SetActive(false);
        darkOverlay.SetActive(false);
    }

    void Pause()
    {
        pauseMenuPanel.SetActive(true);
        darkOverlay.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}