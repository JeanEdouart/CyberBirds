using JetBrains.Annotations;
using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PillarScript : MonoBehaviour
{
    public Vector3 CoordInit = new Vector3();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CoordInit = transform.position;
    }
    private float spawnTimer = 0;
    public GameObject pillarPrefab; // Assignez le prefab du pillar dans l'inspecteur
    public GameObject ScorePrefab;

    void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= 3f)
        {
            if (GameObject.FindGameObjectsWithTag("Pillar").Length < 8) { 
            SpawnNewPillar();
        }
            spawnTimer = 0;
        }
    }

    private void SpawnNewPillar()
    {
        Vector3 CoordRandom = CoordInit;
        CoordRandom.y = UnityEngine.Random.Range(-7, -1);

        if (pillarPrefab != null)
        {
            // Vérifie la zone autour du bas
            Collider2D[] collidersBas = Physics2D.OverlapCircleAll(CoordRandom, 2f);
            // Vérifie la zone autour du haut
            Collider2D[] collidersHaut = Physics2D.OverlapCircleAll(CoordRandom + new Vector3(0, 9, 0), 2f);

            foreach (Collider2D collider in collidersBas)
            {
                if (collider.CompareTag("Pillar"))
                {
                    return; // Trop proche en bas
                }
            }

            foreach (Collider2D collider in collidersHaut)
            {
                if (collider.CompareTag("Pillar"))
                {
                    return; // Trop proche en haut
                }
            }

            // Si ok -> spawn le couple de piliers et le score
            Instantiate(pillarPrefab, CoordRandom, Quaternion.identity);
            Instantiate(pillarPrefab, CoordRandom + new Vector3(0, 9, 0), Quaternion.identity);
            Instantiate(ScorePrefab, CoordRandom + new Vector3(0, 4.5f, 0), Quaternion.identity);
        }
    }

    private void FixedUpdate()
    {
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            PlayerBehaviour player = collision.gameObject.GetComponent<PlayerBehaviour>();
            //Detruit tout les pillars
            GameObject[] pillars = GameObject.FindGameObjectsWithTag("Pillar");
            foreach (GameObject pillar in pillars)
            {
                Destroy(pillar);
            }
            GameObject[] scores = GameObject.FindGameObjectsWithTag("Score");
            foreach (GameObject score in scores)
            {
                Destroy(score);
            }
            player.Die();
        }
        else if (collision.gameObject.tag == "Respawn")
        {
            ResetPosition();
        }
    }
    public void ResetPosition()
    {
        Destroy(gameObject);
    }
}

