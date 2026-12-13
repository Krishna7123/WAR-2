
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public ParticleSystem explosionParticle;

    [Header("Player Movement")]
    public float verticalspeed = 20.0f;
    public float VerticalInput;

    public float minY = -6f;
    public float maxY = 6f;

    public float horizontalSpeed = 10f;
    public float HorizontalInput;

    public float minX = -8f;
    public float maxX = 8f;

    [Header("Shooting")]
    public GameObject projectileprefab;
    public float fireRate = 0.25f;

    public bool GameOver = false;

    [Header("Mobile Controls")]
    public float swipeSensitivity = 1.5f;

    private bool isFiring = false;
    private float nextFireTime = 0f;

    void Start()
    {
    }

    void Update()
    {
        if (GameOver)
            return;

        // PC keyboard movement
        VerticalInput = Input.GetAxis("Vertical");

        float movement = VerticalInput * verticalspeed * Time.deltaTime;

        transform.Translate(Vector3.up * movement);

        // Left and Right movement
        HorizontalInput = Input.GetAxis("Horizontal");

        float horizontalMovement = HorizontalInput * horizontalSpeed * Time.deltaTime;

        transform.Translate(Vector3.forward * horizontalMovement);

        // Mobile controls
        HandleMobileControls();

        // PC shooting
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }

        // Mobile continuous shooting
        if (isFiring && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }

        // Restrict player movement
        Vector3 pos = transform.position;

        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    void HandleMobileControls()
    {
        isFiring = false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            // Right half: Shoot bullets
            if (touch.position.x > Screen.width / 2)
            {
                if (touch.phase != TouchPhase.Ended &&
                    touch.phase != TouchPhase.Canceled)
                {
                    isFiring = true;
                }
            }

            // Left half: Move helicopter
            else
            {
                if (touch.phase == TouchPhase.Moved)
                {
                    float deltaY = touch.deltaPosition.y;
                    float deltaX = touch.deltaPosition.x;
                    // Left and Right movement (Z-axis)
                    float movementX =
                        (deltaX / Screen.width) *
                        (maxX - minX) *
                        swipeSensitivity;

                    // Up and Down movement (Y-axis)
                    float movementY =
                        (deltaY / Screen.height) *
                        (maxY - minY) *
                        swipeSensitivity;

                    transform.Translate(Vector3.forward * movementX);
                    transform.Translate(Vector3.up * movementY);
                }
            }
        }
    }

    void Shoot()
    {
        if (projectileprefab != null)
        {
            Instantiate(
                projectileprefab,
                transform.position,
                projectileprefab.transform.rotation
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            GameOver = true;

            Debug.Log("Game Over!");

            if (explosionParticle != null)
            {
                explosionParticle.Play();
            }
        }
    }
}
