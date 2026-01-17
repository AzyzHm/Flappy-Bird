using UnityEngine;

public class SpeedManager : MonoBehaviour
{
    public static SpeedManager Instance; // singleton instance

    public float pipeSpeed = 5f;      // initial pipe speed
    public float acceleration = 0.1f; // speed increase per second
    public float spawnInterval = 3f; // time interval between spawns
    private float time = 0f;

    private void Awake()
    {
        // Ensure only one instance exists
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
        time += Time.deltaTime;

        if (time > 90f)
        {
            acceleration = 0.5f;
            spawnInterval = 1f;
        }
        if (time > 60f)
        {
            acceleration = 0.3f;
            spawnInterval = 1.5f;
        }
        if (time > 30f)
        {
            acceleration = 0.2f; 
            spawnInterval = 2f;
        }

        

        

        // Gradually increase pipe speed over time
        pipeSpeed += acceleration * Time.deltaTime;
    }
}
