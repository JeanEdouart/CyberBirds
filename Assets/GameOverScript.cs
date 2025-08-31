using UnityEngine;

public class GameOverScript : MonoBehaviour
{
    public GameObject Txt1;
    public GameObject Txt2;
    public GameObject Txt3;
    PlayerBehaviour player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerBehaviour>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player.isDead)
        {
            Txt1.SetActive(true);
            Txt2.SetActive(true);
        }
        else
        {
            Txt1.SetActive(false);
            Txt2.SetActive(false);
        }
        if (player.FirstStart)
        {
            Txt3.SetActive(true);
        }
        else
        {
            Txt3.SetActive(false);
        }
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerBehaviour>();
    }
}
