using UnityEngine;

public class CloudSpawnScript : MonoBehaviour
{
    public GameObject cloudPrefab; // reference to the cloud prefab
    public float spawnInterval = 15f; // time interval between spawns
    private float timer = 0f; // timer to track time since last spawn

    public float heightOffset = 7f; // vertical offset for randomizing cloud height
    // Start is called before the first frame update
    void Start()
    {
        SpawnCloud();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnInterval) // if the timer is less than the spawn interval
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnCloud();
            timer = 0f; // reset the timer
        }
    }

    void SpawnCloud()
    {
        // calculate lowest and highest points for cloud spawn
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        // spawn the cloud at a random height within the specified range
        Instantiate(cloudPrefab, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
}
