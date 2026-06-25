using UnityEngine;

public class Player : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    public bool facingRight = true;
    private AudioSource footstepAudio;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        footstepAudio = GetComponent<AudioSource>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (SoundManager.Instance != null)
        {
            footstepAudio.volume = SoundManager.Instance.sfxSource.volume;
        }

        MovePlayer();
    }

    void MovePlayer()
    {
        if (SoundManager.Instance != null)
        {
            footstepAudio.volume = SoundManager.Instance.currentSFXVolume;
        }

        Vector2 playerInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        rb.linearVelocity = playerInput.normalized * moveSpeed;
        if (playerInput.x < 0)
        {
            spriteRenderer.flipX = true;
            facingRight = false;
        }
        else if (playerInput.x > 0)
        {
            spriteRenderer.flipX = false;
            facingRight = true;
        }

        if (playerInput != Vector2.zero)
        {
            animator.SetBool("IsWalk", true);

            if (!footstepAudio.isPlaying)
            {
                footstepAudio.Play();
            }
        }
        else
        {
            animator.SetBool("IsWalk", false);

            footstepAudio.Stop();
        }
    }
}
