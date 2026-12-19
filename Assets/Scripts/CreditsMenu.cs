using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CreditsMenu : MonoBehaviour
{
    [Header("Menus")]
    public GameObject MainMenuButtons;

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
        }
    }

    public void LoadSpecificLevel(string levelName)
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(levelName);
    }
}
