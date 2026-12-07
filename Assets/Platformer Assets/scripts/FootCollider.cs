using UnityEngine;

public class FootCollider : MonoBehaviour

{
    public float jumpForce = 10f;
    public AudioSource audioSource;
    private Rigidbody2D player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponentInParent<Rigidbody2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy") && player.linearVelocity.y < 0)
        {
            player.linearVelocity = new Vector2(player.linearVelocity.x, jumpForce);
            audioSource.Play();
            
            if (collision.GetComponent<EnemyPatrol>())
            {
                collision.GetComponent<EnemyPatrol>().GotHit();
            }
        }
    }
}
