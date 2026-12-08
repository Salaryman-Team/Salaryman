using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BellhopController : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] public int touchingDamage;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject package;
    [SerializeField] private GameObject rope;
    private LineRenderer lineRenderer;
    private float height;
    private float playerDistance;
    public float ySpeed;
    public float xSpeed;
    public float rateOfChange;
    public float attackRange;
    public float graceArea;
    private bool isFacingRight = true;
    private bool goingUp = false;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        rb = gameObject.GetComponent<Rigidbody2D>();
        height = transform.position.y;
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
    }

    // Update is called once per frame
    void Update()
    {
        lineRenderer.SetPosition(0, new Vector3(transform.position.x, rope.transform.position.y, 0f));
        lineRenderer.SetPosition(1, transform.position);

        playerDistance = player.transform.position.x - transform.position.x;
        ySpeed = Mathf.Abs(playerDistance) / rateOfChange;
        if(player.transform.position.x == transform.position.x)
        {
            float attackRotation = (Mathf.Atan2((player.transform.position.y - transform.position.y), (player.transform.position.x - transform.position.x))) * Mathf.Rad2Deg;
            Instantiate(package, new Vector2(transform.position.x, transform.position.y - 1), Quaternion.Euler(0f, 0f, attackRotation));
        }
        if(player.transform.position.y >= transform.position.y)
        {
            goingUp = true;
            rb.linearVelocityY = ySpeed * Mathf.Abs(playerDistance);
        }
        if (transform.position.y >= height)
            goingUp = false;
        if (!goingUp)
        {
            if (isFacingRight)
            {
                rb.linearVelocityX = xSpeed;
                if (playerDistance > -attackRange)
                    rb.linearVelocityY = -ySpeed * (playerDistance / Mathf.Abs(playerDistance));
            }
            else
            {
                rb.linearVelocityX = -xSpeed;
                if (playerDistance < attackRange)
                    rb.linearVelocityY = ySpeed * (playerDistance / Mathf.Abs(playerDistance));
            }
        }

        bool dontFlip = Mathf.Abs(player.transform.position.x - transform.position.x) < 1;

        if (playerDistance < -attackRange - graceArea && isFacingRight)
            flip();
        else if (playerDistance > attackRange + graceArea && !isFacingRight)
            flip();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Attack"))
        {
            health -= (collision.gameObject.GetComponent<AttackBehaviour>().damage);
            Destroy(collision.gameObject);
            if (health <= 0)
            {
                player.GetComponent<SalarymanController>().bossesBeat++;
                SceneManager.LoadScene("CEO Office");
            }
        }

        if (collision.gameObject.CompareTag("DefenseAttack") && collision.gameObject.GetComponent<AttackBehaviour>() != null)
        {
            health -= (collision.gameObject.GetComponent<AttackBehaviour>().damage);
            if (health <= 0)
            {
                player.GetComponent<SalarymanController>().bossesBeat++;
                SceneManager.LoadScene("CEO Office");
            }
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