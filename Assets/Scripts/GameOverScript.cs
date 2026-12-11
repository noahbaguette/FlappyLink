
using UnityEngine;

public class GameOverScript : MonoBehaviour
{
    public GameObject gameOverScreen;

    void Start()
    {
        gameOverScreen.SetActive(false);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Pillar"))
        {
            gameOverScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
