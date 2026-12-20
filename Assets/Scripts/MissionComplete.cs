using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class CompleteScreen : MonoBehaviour
{
    [SerializeField] private GameObject completeUI;

    public GameObject menuButton;
    public GameObject PauseMenuButtons;
    public static bool isPaused = false;

    public void OnComplete()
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
        completeUI.SetActive(false);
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

        EventSystem.current.SetSelectedGameObject(menuButton);

        completeUI.SetActive(true);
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

    public void Complete()
    {
        completeUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
