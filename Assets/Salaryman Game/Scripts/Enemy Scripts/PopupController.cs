using Unity.VisualScripting;
using UnityEngine;

public class PopupController : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private int attackCooldown;
    [SerializeField] public int touchingDamage;
    [SerializeField] private GameObject popup;
    [SerializeField] private GameObject player;
    public bool canAttack = false;
    private int attackTimer = 10000;
    private bool isFacingRight = true;
    private Rigidbody2D rb;
    private Camera cam;
    [SerializeField] private LayerMask popupLayer;
    [SerializeField] private float minimumPopupSpacing = 1.5f;
    [SerializeField] private int maxSpawnAttempts = 20;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        rb = gameObject.GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 worldPos = cam.ViewportToWorldPoint(new Vector3(Random.Range(0.2f, 0.8f), Random.Range(0.2f, 0.8f), 10f));

        if (canAttack)
        {
            if (attackTimer >= attackCooldown)
            {
                worldPos.z = -5f;
                Instantiate(popup, worldPos, Quaternion.identity);

                attackTimer = 0;
            }
        }

        if (!AmIAboutToWalkOffACliff())
            rb.linearVelocity = new Vector2(player.transform.position.x - transform.position.x, 0).normalized;
        else if (rb.linearVelocityX > 0)
            rb.linearVelocityX -= 0.5f;

        if (Mathf.Abs(player.transform.position.x - transform.position.x) <= 3)
            rb.linearVelocityX = player.transform.position.x - transform.position.x * -1.5f;

        bool dontFlip = Mathf.Abs(player.transform.position.x - transform.position.x) < 1;

        if (player.transform.position.x > transform.position.x && !isFacingRight && !dontFlip)
            flip();
        else if (player.transform.position.x < transform.position.x && isFacingRight && !dontFlip)
            flip();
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
                Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("DefenseAttack") && collision.gameObject.GetComponent<AttackBehaviour>() != null)
        {
            health -= (collision.gameObject.GetComponent<AttackBehaviour>().damage);
            if (health <= 0)
                Destroy(gameObject);
        }
    }

    private bool AmIAboutToWalkOffACliff()
    {
        RaycastHit2D hit;
        if (player.transform.position.x > transform.position.x)
            hit = Physics2D.Raycast(new Vector2(transform.position.x + 2, transform.position.y - 2), new Vector2(2, -2), float.PositiveInfinity);

        else
            hit = Physics2D.Raycast(new Vector2(transform.position.x - 2, transform.position.y - 2), new Vector2(-2, -2), float.PositiveInfinity);

        if (hit.collider.gameObject.CompareTag("Ground") && hit.distance < 1f)
            return false;

        return true;
    }

    private void flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}