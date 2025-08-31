using UnityEngine;
//Empty object between pillars to count score
public class ScoreScript : MonoBehaviour
{
    void Start()
    {
    }
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            PlayerBehaviour player = collision.gameObject.GetComponent<PlayerBehaviour>();
            player.AddScore(1);
            Destroy(gameObject);
        }
    }
}
