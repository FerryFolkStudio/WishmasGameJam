using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MainMenu : MonoBehaviour
{
    [Header("Menus")]
    public GameObject MainMenuButtons;

    [Header("Buttons")]
    public GameObject PlayButton;

    [Header("Input")]
    public InputActionReference navigateAction;

    private bool usingController = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        EventSystem.current.SetSelectedGameObject(null);
    }

    void OnEnable()
    {
        navigateAction.action.Enable();
        navigateAction.action.performed += OnNavigate;
    }

    void OnDisable()
    {
        navigateAction.action.performed -= OnNavigate;
        navigateAction.action.Disable();
    }

    void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.delta.ReadValue().sqrMagnitude > 0.01f)
        {
            if (usingController)
            {
                usingController = false;
                Cursor.visible = true;
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }

    private void OnNavigate(InputAction.CallbackContext context)
    {
        if (EventSystem.current.currentSelectedGameObject == null)
        {
            usingController = true;
            Cursor.visible = false;
            EventSystem.current.SetSelectedGameObject(PlayButton);
        }
    }

    public void LoadSpecificLevel(string levelName)
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(levelName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}