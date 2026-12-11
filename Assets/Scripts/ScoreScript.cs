
using UnityEngine;
using TMPro;

public class ScoreScript : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    int score = 0;

    void Start()
    {
        scoreText.text = "Score : " + score;
    }

    public void AddPoint()
    {
        score++;

        scoreText.text = "Score : " + score;
    }
}
