using UnityEngine;

public class PlayerBehaviour : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource audioSource;
    public float JUMP_FORCE;
    bool jumpPressed = false;
    public int score = 0;
    public bool isDead = false;
    public bool FirstStart = true;

    public AudioClip flapClip;
    public AudioClip deathClip;
    public AudioClip ScoreClip;
    void Start()
    {
        Time.timeScale = 0;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            if(FirstStart)
            {
                FirstStart = false;
                Time.timeScale = 1;
            }
            jumpPressed = true;
        }
    }

    private void FixedUpdate()
    {
        if(jumpPressed && !isDead)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(Vector2.up * JUMP_FORCE, ForceMode2D.Impulse);

            animator.SetTrigger("Flying");
            audioSource.PlayOneShot(flapClip);
            jumpPressed = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
    }

    public void Die()
    {
        Debug.Log("Player Died");
        animator.SetTrigger("Dead");
        isDead = true;
        audioSource.PlayOneShot(deathClip);
    }

    public void AddScore(int value)
    {
        score += value;
        Debug.Log("Score: " + score);
        audioSource.PlayOneShot(ScoreClip);
    }

    public int GetScore()
    {
        return score;
    }
}
