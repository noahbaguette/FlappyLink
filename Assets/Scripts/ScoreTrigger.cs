
using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ScoreScript scoreScript = GameObject.FindAnyObjectByType<ScoreScript>();

            scoreScript.AddPoint();
        }
    }
}
