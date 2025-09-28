using Mirror.Examples.Basic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public GameObject PlayerInfo;
    public GameObject Crosshair;
    public static bool isPaused = false;
    [SerializeField] private InputActionAsset playerControls;
    private string player = "Player";
    public InputAction pauseAction; // Assign this in the Inspector

    private GameObject settingsMenuUI;

    private void OnEnable()
    {
        FindFirstObjectByType<SettingsController>(FindObjectsInactive.Include).cancelButton.onClick.AddListener(ToggleSettings);
        FindFirstObjectByType<SettingsController>(FindObjectsInactive.Include).saveButton.onClick.AddListener(ToggleSettings);

        pauseAction = playerControls.FindActionMap("Player").FindAction("Pause");
        pauseAction.Enable();
        pauseAction.performed += ctx => TogglePause();
    }

    private void OnDisable()
    {
        pauseAction.Disable();
    }

    public void TogglePause()
    {

        isPaused = !isPaused;
        pauseMenuUI.SetActive(isPaused);
        PlayerInfo.SetActive(!isPaused);
        Crosshair.SetActive(!isPaused);

        Debug.Log("TogglePause Reached");

        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }

    public void ToggleSettings()
    {
        if (settingsMenuUI == null)
        {
            settingsMenuUI = FindFirstObjectByType<SettingsController>(FindObjectsInactive.Include).gameObject;
        }

        if (settingsMenuUI != null)
        {
            settingsMenuUI.SetActive(!settingsMenuUI.activeSelf);
            pauseMenuUI.SetActive(!pauseMenuUI.activeSelf);
        }
        else
        {
            Debug.LogWarning("Settings menu UI not found.");
        }

    }
}