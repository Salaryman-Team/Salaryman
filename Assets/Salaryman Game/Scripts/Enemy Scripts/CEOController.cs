using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CEOController : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private int attackCooldown;
    [SerializeField] public int touchingDamage;
    [SerializeField] public int bulletsPerAttack = 3;
    [SerializeField] private GameObject rangedAttack;
    [SerializeField] private GameObject meleeAttack;
    [SerializeField] private GameObject popUp;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject neutralPosition;
    private LineRenderer lineRenderer;
    public bool canAttack = false;
    public bool canTeleport = false;
    private int attackTimer = 10000;
    private float standingHeight = 0;
    public float flyingHeight;
    private int attackCount = 0;
    private float attackRotation;
    private float playerDistance;
    private bool isFacingRight = true;
    public float ySpeed;
    public float xSpeed;
    public float rateOfChange;
    public float attackRange;
    public float graceArea;
    private bool goingUp = false;
    private Rigidbody2D rb;
    private Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = neutralPosition.transform.position;
        player = GameObject.Find("Player");
        rb = gameObject.GetComponent<Rigidbody2D>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        cam = Camera.main;
        standingHeight = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (canAttack)
        {
            if (!AmIAboutToWalkOffACliff())
                rb.linearVelocity = new Vector2(player.transform.position.x - transform.position.x, 0).normalized;
            else if (Mathf.Abs(rb.linearVelocityX) > 0)
                rb.linearVelocityX = 0;

            if (attackTimer >= attackCooldown)
            {
                if (attackCount == 0)
                    attackCooldown = attackCooldown / 6;
                Popup();
                int choice = Random.Range(0, 3);
                if (choice == 0)
                    Snipe();
                if (choice == 1)
                    Melee();
                if (choice == 2)
                    Fly();
                if (choice == 3)
                    Aim();
                attackTimer = 0;
                attackCount++;

                if (attackCount == bulletsPerAttack)
                {
                    attackCooldown *= 6;
                    attackCount = 0;
                }
            }
        }

        bool dontFlip = Mathf.Abs(player.transform.position.x - transform.position.x) < 1;

        if (player.transform.position.x > transform.position.x && !isFacingRight && !dontFlip)
            flip();
        else if (player.transform.position.x < transform.position.x && isFacingRight && !dontFlip)
            flip();
    }

    void Popup()
    {
        Vector3 worldPos = cam.ViewportToWorldPoint(new Vector3(Random.Range(0.2f, 0.8f), Random.Range(0.2f, 0.8f), 10f));
        worldPos.z = -5f;
        Instantiate(popUp, worldPos, Quaternion.identity);
    }

    void Snipe()
    {
        lineRenderer.SetPosition(0, player.transform.position);
        lineRenderer.SetPosition(1, transform.position);

        if (attackTimer >= attackCooldown)
        {
            canTeleport = true;

            attackRotation = (Mathf.Atan2((player.transform.position.y - transform.position.y), (player.transform.position.x - transform.position.x))) * Mathf.Rad2Deg;
            if (attackRotation < 0)
                attackRotation += 360;

            if (isFacingRight)
                Instantiate(rangedAttack, new Vector2(transform.position.x + 1, transform.position.y), Quaternion.Euler(0f, 0f, attackRotation));
            else
                Instantiate(rangedAttack, new Vector2(transform.position.x - 1, transform.position.y), Quaternion.Euler(0f, 0f, attackRotation));
        }

        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, transform.position);
        transform.position = neutralPosition.transform.position;
    }

    void Melee()
    {
        transform.position = player.transform.position;
        Instantiate(meleeAttack, new Vector2(transform.position.x, transform.position.y), Quaternion.identity);
        transform.position = neutralPosition.transform.position;
    }
    
    void Fly()
    {
        while(transform.position.y < flyingHeight)
            rb.linearVelocityY += 5;

        playerDistance = player.transform.position.x - transform.position.x;
        ySpeed = Mathf.Abs(playerDistance) / rateOfChange;

        if (player.transform.position.y >= transform.position.y)
        {
            goingUp = true;
            rb.linearVelocityY = ySpeed * Mathf.Abs(playerDistance);
        }
        if (transform.position.y >= flyingHeight)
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

        while (transform.position.y != standingHeight)
            rb.linearVelocityY -= 5;
    }

    void Aim()
    {
        attackRotation = (Mathf.Atan2((player.transform.position.y - transform.position.y), (player.transform.position.x - transform.position.x))) * Mathf.Rad2Deg;
        if (attackRotation < 0)
            attackRotation += 360;

        if (isFacingRight)
            Instantiate(rangedAttack, new Vector2(transform.position.x + 1, transform.position.y), Quaternion.Euler(0f, 0f, attackRotation));
        else
            Instantiate(rangedAttack, new Vector2(transform.position.x - 1, transform.position.y), Quaternion.Euler(0f, 0f, attackRotation));
    }

    private void FixedUpdate()
    {
        attackTimer++;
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
                player.GetComponent<SalarymanController>().inSelection = true;
                SceneManager.LoadScene("Win Screen");
            }
        }

        if (collision.gameObject.CompareTag("DefenseAttack") && collision.gameObject.GetComponent<AttackBehaviour>() != null)
        {
            health -= (collision.gameObject.GetComponent<AttackBehaviour>().damage);
            if (health <= 0)
            {
                player.GetComponent<SalarymanController>().bossesBeat++;
                player.GetComponent<SalarymanController>().inSelection = true;
                SceneManager.LoadScene("Win Screen");
            }
        }
    }

    private bool AmIAboutToWalkOffACliff()
    {
        int layerMask = ~LayerMask.GetMask("Ignore Me Please ", "Ignore Raycast");
        bool result = true;

        RaycastHit2D hit;
        if (player.transform.position.x > transform.position.x)
            hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y), new Vector2(2, -2), float.PositiveInfinity, layerMask);
        else
            hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y), new Vector2(-2, -2), float.PositiveInfinity, layerMask);

        if (hit.collider.gameObject.CompareTag("Ground") && hit.distance < 1)
            result = false;

        return result;
    }

    private void flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}