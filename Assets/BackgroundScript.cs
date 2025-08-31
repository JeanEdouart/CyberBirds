using UnityEngine;

public class BackgroundScript : MonoBehaviour
{
    public float scrollSpeed = 2f;
    private float spriteWidth;
    private Transform nextBackground;
    PlayerBehaviour player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerBehaviour>();
        spriteWidth = GetComponent<SpriteRenderer>().bounds.size.x;

        // Trouver l'autre background (ils partagent le même tag "Background")
        foreach (GameObject bg in GameObject.FindGameObjectsWithTag("Background"))
        {
            if (bg != gameObject)
                nextBackground = bg.transform;
        }
    }

    void FixedUpdate()
    {
        if (player != null && !player.isDead)
        {
            transform.position += Vector3.left * scrollSpeed * Time.fixedDeltaTime;

            // Si ce background est complètement sorti de l'écran à gauche
            if (transform.position.x <= -spriteWidth)
            {
                spriteWidth = spriteWidth - 0.1f; // Ajustement pour éviter les bugs
                // On le replace directement à droite de son voisin
                transform.position = new Vector3(
                    nextBackground.position.x + spriteWidth,
                    transform.position.y,
                    transform.position.z
                );
            }
        }
    }
}
