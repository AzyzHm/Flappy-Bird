using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseMenuUI; // reference to the pause menu panel
    public GameObject GameOverUI; // reference to the game over screen
    public GameObject firstSelectedButton; 

    public static bool GameIsPaused = false;

    private Keybindings controls;

    private void Awake()
    {
        controls = new Keybindings();
        controls.Gameplay.Pause.performed += OnPause;
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();
    }

    private void OnDisable()
    {
        controls.Gameplay.Disable();
    }

    private void OnPause(InputAction.CallbackContext ctx)
    {
        if (GameOverUI != null && GameOverUI.activeInHierarchy)
            return;

        if (GameIsPaused)
            Resume();
        else
            Pause();
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false); // Hide the menu
        Time.timeScale = 1f;          // Unfreeze time
        GameIsPaused = false;

        // Only auto-select UI if a gamepad is present
        if (Gamepad.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }

    public void Pause()
    { 
        if (GameOverUI != null && GameOverUI.activeInHierarchy)
            return;

        pauseMenuUI.SetActive(true);  // Show the menu
        Time.timeScale = 0f;          // Freeze time
        GameIsPaused = true;

        // Only auto-select UI if a gamepad is present
        if (Gamepad.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }

    public void LoadMainMenu()
    {
        // Unfreeze time before leaving the scene
        Time.timeScale = 1f;
        GameIsPaused = false;

        // Replace "MainMenu" with the exact name of your menu scene
        SceneManager.LoadScene("MainMenu");
    }
}
