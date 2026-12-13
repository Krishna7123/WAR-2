using UnityEngine;

public class MoveGround : MonoBehaviour
{
    public float Speed = 10.0f;
    public PlayerController PlayerControllerScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerControllerScript.GameOver == false)
        {
            transform.Translate(Vector3.right * Time.deltaTime * -Speed);
        }

    }
}
