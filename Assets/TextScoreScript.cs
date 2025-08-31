using UnityEngine;
using UnityEngine.UI;

public class TextScoreScript : MonoBehaviour
{
    private Text scoreText;
    PlayerBehaviour player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = GetComponent<Text>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerBehaviour>();
        if (player == null)
        {
            Debug.LogError("PlayerBehaviour component not found on the Player object.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            scoreText.text = "Score: " + player.GetScore();
        }

    }
}
