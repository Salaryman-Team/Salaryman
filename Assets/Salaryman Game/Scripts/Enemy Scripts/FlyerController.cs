using Unity.VisualScripting;
using UnityEngine;

public class FlyerController : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] public int touchingDamage;
    [SerializeField] private GameObject player;
    private float height;
    private float playerDistance;
    public float ySpeed;
    public float xSpeed;
    public float rateOfChange;
    public float attackRange;
    public float graceArea;
    private bool isFacingRight = true;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        rb = gameObject.GetComponent<Rigidbody2D>();
        height = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        ySpeed = Mathf.Abs(playerDistance) / rateOfChange;
        playerDistance = player.transform.position.x - transform.position.x;

        if(isFacingRight)
        {
            rb.linearVelocityX = -xSpeed;
            if (playerDistance > -attackRange)
                    rb.linearVelocityY = ySpeed * (playerDistance / Mathf.Abs(playerDistance));
        }
        else
        {
            rb.linearVelocityX = xSpeed;
            if (playerDistance < attackRange)
                    rb.linearVelocityY = ySpeed * (playerDistance / Mathf.Abs(playerDistance));
        }

        bool dontFlip = Mathf.Abs(player.transform.position.x - transform.position.x) < 1;

        if (playerDistance < -attackRange - graceArea && !isFacingRight)
            flip();
        else if (playerDistance > attackRange + graceArea && isFacingRight)
            flip();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Attack"))
        {
            health -= (collision.gameObject.GetComponent<AttackBehaviour>().damage);
            Destroy(collision.gameObject);
            if (health <= 0)
                Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("DefenseAttack") && collision.gameObject.GetComponent<AttackBehaviour>() != null)
        {
            health -= (collision.gameObject.GetComponent<AttackBehaviour>().damage);
            if (health <= 0)
                Destroy(gameObject);
        }
    }

    private void flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}