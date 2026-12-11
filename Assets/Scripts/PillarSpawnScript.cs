
using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
    public GameObject PillierPrefab;

    float timer = 0f;

    private void SpawnPillar()
    {
        // Récupère la position et la rotation du Spawn
        Vector3 position = transform.position;
        Quaternion rotation = transform.rotation;

        // Crée un décalage vertical aléatoire
        float randomY = Random.Range(-2f, 2f);

        // Ajoute le décalage à la position Y de départ
        position = new Vector3(position.x, position.y + randomY, 0f);

        // Crée les piliers
        Instantiate(PillierPrefab, position, rotation);
    }

    void Update()
    {
        // Fait avancer le chronomètre
        timer += Time.deltaTime;

        // Vérifie si 2 secondes sont écoulées
        if (timer >= 2f)
        {
            SpawnPillar();

            Debug.Log("Nouveaux piliers !");

            // Remet le chronomètre à zéro
            timer = 0f;
        }
    }
}
