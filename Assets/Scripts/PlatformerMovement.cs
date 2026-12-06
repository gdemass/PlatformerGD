using UnityEngine;

public class PlatformerMovement : MonoBehaviour
{
public float moveSpeed =5f;
public float jumpForce = 10f;
private float moveDir = 0;
private Rigidbody2D rb;

public Animator animator;
public SpriteRenderer sprite;



//to check if the player is on the ground
private bool isGrounded = false;
private bool onPlatform = false;
public Transform groundCheck; 
public float groundCheckRadius;
public LayerMask groundLayer;
public LayerMask platformLayer;
private Vector3 spawnLocation;

public GameObject SFXPlayer;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite  = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
    }


    void Update()
    {
        if(Input.GetKey(KeyCode.A))moveDir = -1f; //moving left
        if(Input.GetKey(KeyCode.D))moveDir = 1f; //moving right
        

        if(
            //if you are not pressing A or D, or if you are pressing both A and D at the same time,
            //then you wont move
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))|| //pressing none
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)) //pressing both
          ) moveDir = 0;

            if (moveDir < 0 ) sprite.flipX =true;
            else if (moveDir > 0) sprite.flipX = false;

            rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
            animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
            if(isGrounded || onPlatform) animator.SetBool("IsJumping", false);
            else animator.SetBool("IsJumping", true);

            if(Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if(transform.position.y < -7)
        {
            transform.position = spawnLocation;
        }
    }
private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        if(onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);
    }
 private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Coin"))
        {
          GameObject temp = Instantiate(SFXPlayer, transform.position, Quaternion.identity);
          Destroy(temp, 1f);
          Destroy(collision.gameObject);
        }

         {
        if(collision.gameObject.CompareTag("Fruit"))
        {
          GameObject temp = Instantiate(SFXPlayer, transform.position, Quaternion.identity);
          Destroy(temp, 1f);
          Destroy(collision.gameObject);
          jumpForce += 3f;
        }
    }
    }

    
}
