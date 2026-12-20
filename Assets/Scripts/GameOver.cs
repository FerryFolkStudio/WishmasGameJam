using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
public class GameOver : MonoBehaviour
{
    [SerializeField] private GameObject gameOverUI;

    public GameObject RestartButton;
    public GameObject PauseMenuButtons;
    public static bool isPaused = false;

    public void OnGameOver()
    {
        if (isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }
    public void Resume()
    {
        EventSystem.current.SetSelectedGameObject(null);
        gameOverUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Pause()
    {
        Debug.Log("Pausing game...");

        if (EventSystem.current.currentSelectedGameObject != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        EventSystem.current.SetSelectedGameObject(RestartButton);

        gameOverUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {

        Resume();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void GaneOver()
    {
        gameOverUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
