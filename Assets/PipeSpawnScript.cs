using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipePrefab; // reference to the pipe prefab
    private float timer = 0f; // timer to track time since last spawn

    public float heightOffset = 5f; // vertical offset for randomizing pipe height

    // Start is called before the first frame update
    void Start()
    {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if(timer < SpeedManager.Instance.spawnInterval) // if the timer is less than the spawn interval
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0f; // reset the timer
        }
    }

    void SpawnPipe()
    {
        // calculate lowest and highest points for pipe spawn
        float lowestPoint = transform.position.y - heightOffset; 
        float highestPoint = transform.position.y + heightOffset;

        // spawn the pipe at a random height within the specified range
        Instantiate(pipePrefab, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
}
