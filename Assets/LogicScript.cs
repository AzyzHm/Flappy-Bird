using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    public int PlayerScore = 0;
    public Text ScoreText;

    public GameObject GameOver; // reference to the game over screen
    public GameObject firstSelectedButton;

    public AudioSource audioSource; // reference to the AudioSource component

    public AudioClip PointAddedSound; // sound when point is added
    public AudioClip GameOverSound; // sound when game is over

    // Add score and update the score text
    public void AddScore(int ScoreToAdd)
    {
        if (GameOver != null && GameOver.activeSelf) // if the game is over, do not add score
        {
            return;
        }

        PlayerScore += ScoreToAdd;
        audioSource.PlayOneShot(PointAddedSound);
        ScoreText.text = PlayerScore.ToString();
    }

    // restart the game
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }


    // Game Over function
    public void GameOverFunction()
    {
        GameOver.SetActive(true); // show the game over screen

        // Only auto-select UI if a gamepad is present
        if (Gamepad.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }

        audioSource.PlayOneShot(GameOverSound);
    }
}
