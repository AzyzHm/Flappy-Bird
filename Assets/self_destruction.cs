using UnityEngine;

public class SelfDestruct : MonoBehaviour
{
    // Adjust this to match the length of your animation
    public float lifetime = 1f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
