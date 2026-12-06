using UnityEngine;

public class PatrollingEnemy : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    public float speed = 4f;

    public bool takingDamage = false;
    public bool isDead = false;

    public Transform pointLeft;
    public Transform pointRight;

    private Animator animator;


    private Transform currentPoint;

    void Start()
    {
       rb = GetComponent<Rigidbody2D>();
       sprite = GetComponent<SpriteRenderer>();
       currentPoint = pointRight.transform;
       animator = GetComponent<Animator>();
    }

    //im so confused //patrolling between two points i guess
    void Update()
    {
       Vector2 point = currentPoint.position - transform.position;
       if (!takingDamage)
       {
            if(currentPoint == pointRight) rb.linearVelocity = new Vector2(speed, rb. linearVelocity.y);
            else rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);
       }

       if (isDead) Destroy(gameObject);


       if (Mathf.Abs(transform.position.x - currentPoint.position.x) < 0.5f)
       {
            if(currentPoint == pointRight) 
            {
                currentPoint = pointLeft;
                sprite.flipX = true;
            } 
            
            else 
            {
                currentPoint = pointRight;
                sprite.flipX = false;
            }
       }
    }
    public void GotHit()
    {
        animator.Play("EnemyDeath");
        
    }
}
