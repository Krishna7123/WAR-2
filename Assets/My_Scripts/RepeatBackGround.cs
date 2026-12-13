using UnityEngine;

public class RepeatBackGround : MonoBehaviour
{
    
    private Vector3 startpos;
    private float repeatweadth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created//11,-18
    void Start()
    {
        startpos = transform.position;
        repeatweadth = GetComponent<BoxCollider>().size.x / 2;
    }

    // Update is called once per frame
    void Update()
    {

        if (transform.position.x < startpos.x - repeatweadth)
        {
            transform.position = startpos;
        }
        

    }
}
