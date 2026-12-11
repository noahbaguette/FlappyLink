
using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    public float moveSpeed = 2f;

    void Update()
    {
        // Déplace les piliers vers la gauche
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);

        // Vérifie si les piliers sont sortis de l'écran
        if (transform.position.x < -11.35f)
        {
            Destroy(gameObject);
        }
    }
}
