
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    public float Speed = 30.0f;

    public PlayerController PlayerControllerScript;

    public AudioClip destroySound;

    [Header("Explosion Effect")]
    public GameObject explosionPrefab;

    void Start()
    {
        GameObject player = GameObject.Find("Player");

        if (player != null)
        {
            PlayerControllerScript =
                player.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        if (PlayerControllerScript != null &&
            !PlayerControllerScript.GameOver)
        {
            transform.Translate(
                Vector3.left * Time.deltaTime * Speed,
                Space.World
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayDestroySound();

            if (PlayerControllerScript != null)
            {
                PlayerControllerScript.GameOver = true;
            }

            Destroy(other.gameObject);
            Destroy(gameObject);
        }

        if (other.CompareTag("Bullet"))
        {
            ScoreUpdate.score += 1;

            PlayDestroySound();

            // Create explosion at enemy position
            if (explosionPrefab != null)
            {
                Vector3 explosionPosition = transform.position;

                explosionPosition.z = -1f;

                GameObject explosion = Instantiate(
                    explosionPrefab,
                    explosionPosition,
                    Quaternion.identity
                );

                Debug.Log("Explosion created at: " + explosionPosition);

                Destroy(explosion, 2f);
            }

            Destroy(gameObject);
            Destroy(other.gameObject);
        }
    }

    void PlayDestroySound()
    {
        if (destroySound != null)
        {
            GameObject tempAudioObject =
                new GameObject("TempAudio");

            AudioSource audioSource =
                tempAudioObject.AddComponent<AudioSource>();

            audioSource.clip = destroySound;
            audioSource.Play();

            Destroy(tempAudioObject, destroySound.length);
        }
    }
}
