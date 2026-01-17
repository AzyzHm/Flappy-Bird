using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudMoveScript : MonoBehaviour {

    public float speed = 4f; // speed of cloud movement
    public float leftBound = -35f; // left boundary to destroy cloud

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // delete cloud when it goes off screen
        if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }


        transform.position = transform.position + Vector3.left * speed * Time.deltaTime;
    }
}
