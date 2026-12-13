using UnityEngine;
using UnityEngine.SceneManagement;

public class MainTOMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
        ScoreUpdate.score = 0;
    }
}
