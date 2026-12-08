using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChefController : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private int attackCooldown;
    [SerializeField] public int touchingDamage;
    [SerializeField] public int bulletsPerAttack = 3;
    [SerializeField] private GameObject attack;
    [SerializeField] private GameObject ad;
    [SerializeField] private GameObject player;
    public bool canAttack = false;
    private int attackTimer = 10000;
    private int attackCount = 0;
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
                rb.linearVelocity = new Vector2((player.transform.position.x - transform.position.x) * 1.2f, 0).normalized;
            else if (Mathf.Abs(rb.linearVelocityX) > 0)
                rb.linearVelocityX = 0;

            if (attackTimer >= attackCooldown)
            {
                if (attackCount == 0)
                    attackCooldown = attackCooldown / 6;

                int choice = Random.Range(1, 100);
                if (choice > 50)
                {
                    worldPos.z = -5f;
                    Instantiate(ad, worldPos, Quaternion.identity);
                }
                else
                {
                    if (isFacingRight)
                        Instantiate(attack, new Vector2(transform.position.x + 1, transform.position.y), Quaternion.identity);
                    else
                        Instantiate(attack, new Vector2(transform.position.x - 1, transform.position.y), new Quaternion(0, 0, 180, 1));
                }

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
                SceneManager.LoadScene("Level Select");
            }
        }

        if (collision.gameObject.CompareTag("DefenseAttack") && collision.gameObject.GetComponent<AttackBehaviour>() != null)
        {
            health -= (collision.gameObject.GetComponent<AttackBehaviour>().damage);
            if (health <= 0)
            {
                player.GetComponent<SalarymanController>().bossesBeat++;
                SceneManager.LoadScene("Level Select");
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