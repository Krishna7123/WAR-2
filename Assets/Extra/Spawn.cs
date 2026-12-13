using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject[] helicoptorprefabs;
    private float spownposz = 7;
    private float spownposx = 25;
    private float spownposy = 5;
    private float startdelay = 2;
    private float spawninterwal = 1.5f;
    public PlayerController PlayerControllerScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        InvokeRepeating("SpownRandomHelicoptor", startdelay, spawninterwal);

    }

    // Update is called once per frame
    void Update()
    {


    }
    void SpownRandomHelicoptor()
    {
        if (PlayerControllerScript.GameOver == false)
        {
            Vector3 sponpos = new Vector3(spownposx, Random.Range(-spownposy, spownposy), spownposz);
            int Index = Random.Range(0, helicoptorprefabs.Length);

            // Instantiate and ensure it's active
            GameObject newHelicopter = Instantiate(helicoptorprefabs[Index], sponpos, helicoptorprefabs[Index].transform.rotation);
            newHelicopter.SetActive(true); // Ensure it's enabled
        }
    }

}
