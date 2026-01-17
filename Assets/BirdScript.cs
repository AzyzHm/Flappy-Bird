using UnityEngine;
using UnityEngine.InputSystem;

public class BirdScript : MonoBehaviour
{
    private Keybindings controls; // creating a reference to the Keybindings
    public Rigidbody2D rb; // creating a reference to the Rigidbody component
    public GameObject explosionPrefab; // reference to the explosion prefab

    private float difficultyInterval = 5f; // time interval to increase difficulty
    private float gravityIncreaseAmount = 0.1f; // amount to increase gravity scale

    public AudioSource audioSource; // creating a reference to the AudioSource component
    public AudioClip FlappingSound; // sound when the bird flaps

    public Animator wingAnimator; // reference to the wing animator


    public float upForce = 10f; // force applied when space is pressed

    public LogicScript logic; // reference to the LogicScript
    public bool isDead = false; // to check if the bird is dead

    private void Awake()
    {
        controls = new Keybindings();

        // Register callbacks
        controls.Gameplay.Flap.performed += OnFlap;
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();
    }

    private void OnDisable()
    {
        controls.Gameplay.Disable();
    }

    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();


        InvokeRepeating("IncreaseDifficulty", difficultyInterval, difficultyInterval);

    }

    private void OnFlap(InputAction.CallbackContext ctx)
    {
        if (isDead) return;

        if (PauseMenuController.GameIsPaused) return;

        rb.velocity = Vector2.up * upForce;
        audioSource.PlayOneShot(FlappingSound);

        if (wingAnimator != null)
            wingAnimator.SetTrigger("Flap");
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseMenuController.GameIsPaused) return;
        if (transform.position.y > 20 || transform.position.y < -20) // if the bird goes out of bounds
        {
            Die();
        }
    }

    // when the bird collides with a pipe
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;
        }
        Die();
    }


    private void Die()
    {
        logic.GameOverFunction();
        isDead = true;
        Destroy(gameObject);
    }
    void IncreaseDifficulty()
    {
        // Add the amount to the current gravity scale
        rb.gravityScale += gravityIncreaseAmount;
    }
}
