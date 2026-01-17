using UnityEngine;
using UnityEngine.SceneManagement; // You MUST add this line to load scenes

public class SplashLoader : MonoBehaviour
{
    // Set your delay to 5 seconds
    public float delayInSeconds = 5f;

    // The name of the scene to load
    public string sceneToLoad = "MainMenu";

    // Start is called when the scene first loads
    void Start()
    {
        // Call the "LoadNextScene" function after "delayInSeconds"
        Invoke("LoadNextScene", delayInSeconds);
    }

    void LoadNextScene()
    {
        // Load the scene
        SceneManager.LoadScene(sceneToLoad);
    }
}
