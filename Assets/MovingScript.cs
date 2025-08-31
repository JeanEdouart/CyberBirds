using UnityEngine;

public class MovingScript : MonoBehaviour
{
    PlayerBehaviour player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerBehaviour>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        if (!player.isDead)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerBehaviour>();
            transform.position += Vector3.left * Time.fixedDeltaTime * 2f;
        }
    }
}
