using UnityEngine;

public class DestroyOutOfBound : MonoBehaviour
{
    private float leftBound = -24;
    private float rightBound = 25;
   // public bool gameOver = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.x > rightBound)
        {
            Destroy(gameObject);

        }
    }
}
