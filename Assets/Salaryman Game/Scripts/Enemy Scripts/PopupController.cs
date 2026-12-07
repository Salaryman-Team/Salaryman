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
            if (!AmIAboutToWalkOffACliff())
                rb.linearVelocity = new Vector2(player.transform.position.x - transform.position.x, 0).normalized;
            else if (Mathf.Abs(rb.linearVelocityX) > 0)
                rb.linearVelocityX = 0;
            if (Mathf.Abs(player.transform.position.x - transform.position.x) <= 3 && Mathf.Abs(player.transform.position.y - transform.position.y) <= 5)
                rb.linearVelocityX = player.transform.position.x - transform.position.x * -1.5f;

            if (attackTimer >= attackCooldown)
            {
                worldPos.z = -5f;
                Instantiate(popup, worldPos, Quaternion.identity);

                attackTimer = 0;
            }
        }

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