using UnityEngine;

public class PlatformerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float moveDir = 0;
    private Rigidbody2D rb;
    private bool isGrounded = false;
    private bool onPlatform = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer;
    public LayerMask platformLayer;
    private Animator animator;
    private SpriteRenderer sprite;
    private Vector3 spawnLocation;
    public GameObject sfxPlayer;
    public float knockbackForce = 10f;
    private bool gettingKnockback = false;
    private AudioSource audioSource;

    //defines the normal and rolling collider.
    public Collider2D normalCollider;
    public Collider2D dashCollider;
    //a bool that checks when rolling is activated
    private float dashTimer = 0f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // roll timer and resets the player post roll
        if (dashTimer > 0)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0)
            {
                dashCollider.enabled = false;
                normalCollider.enabled = true;
            }
            return;
        }
        //keybind for rolling
        if (Input.GetKeyDown(KeyCode.LeftShift) && (isGrounded || onPlatform))
        {
            //Switches the colliders
            dashTimer = 1f; 
            normalCollider.enabled = false;
            dashCollider.enabled = true;
            //checks the direction of the player then propels them in that direction
            if (sprite.flipX)
            {
                rb.linearVelocity = new Vector2(-9f, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(9f, rb.linearVelocity.y);
            }
            return;
        }
        
        if (Input.GetKey(KeyCode.A)) moveDir = -1f;
        if (Input.GetKey(KeyCode.D)) moveDir = 1f;
        
        if (
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) ||
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D))
            ) moveDir = 0;
            
        if(!gettingKnockback) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        
        if (rb.linearVelocity.x < 0) sprite.flipX = true;
        else if (rb.linearVelocity.x > 0) sprite.flipX = false;
       
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        if (isGrounded || onPlatform) animator.SetBool("IsJumping", false);
        else animator.SetBool("IsJumping", true);
        
        if(Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            audioSource.Play();
        }
        if(transform.position.y < -15)
        {
            transform.position = spawnLocation;
        }

    }
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        
        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer); ;
        if (onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if (isGrounded) gettingKnockback = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Coin"))
        {
            GameObject temp = Instantiate(sfxPlayer, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            Destroy(collision.gameObject);
        }
        else if(collision.gameObject.CompareTag("Enemy") && (isGrounded || onPlatform))
        {
            gettingKnockback = true;
            if(collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, jumpForce);
            }
            else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, jumpForce);
            }
        }
    }
}
