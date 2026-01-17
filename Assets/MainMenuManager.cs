using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // You MUST add this line to load scenes

public class MainMenuManager : MonoBehaviour
{
    public GameObject firstSelectedButton;

    private void OnEnable()
    {
        // Only auto-select UI if a gamepad is present
        if (Gamepad.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}