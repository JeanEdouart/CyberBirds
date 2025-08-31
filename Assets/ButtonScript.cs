using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonScript : MonoBehaviour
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
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerBehaviour>();
        if (player.isDead && Input.GetKeyDown(KeyCode.Space))
        {
            RestartGame();
        }
    }
    public void RestartGame()
    {
        SceneManager.LoadScene("SampleScene");

    }
}
