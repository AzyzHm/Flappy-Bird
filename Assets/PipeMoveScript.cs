using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float leftBound = -35f; // left boundary to destroy pipe

    void Update()
    {
        // Get current speed from SpeedManager every frame
        float speed = SpeedManager.Instance.pipeSpeed;

        // Move the pipe
        transform.position += Vector3.left * speed * Time.deltaTime;

        // Delete pipe when it goes off screen
        if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
    }
}
