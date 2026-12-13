using TMPro;
using UnityEngine;

public class ScoreUpdate : MonoBehaviour
{

    public static int score = 0;
    public TextMeshProUGUI scoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Score:" + score;
    }
}
