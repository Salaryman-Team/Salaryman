using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SecretaryController : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private int attackCooldown;
    [SerializeField] public int touchingDamage;
    [SerializeField] public int bulletsPerAttack = 3;
    [SerializeField] private int range;
    [SerializeField] private GameObject attack;
    [SerializeField] private GameObject player;
    public bool canAttack = false;
    private int attackTimer = 10000;
    private int attackCount = 0;
    private float attackRotation;
    private bool isFacingRight = true;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Mathf.Abs(player.transform.position.x - gameObject.transform.position.x) > range)
            canAttack = true;
        if (canAttack)
        {
            if (attackTimer >= attackCooldown)
            {
                attackRotation = (Mathf.Atan2((player.transform.position.y - transform.position.y), (player.transform.position.x - transform.position.x))) * Mathf.Rad2Deg;
                if (attackRotation < 0)
                    attackRotation += 360;

                if (attackCount == 0)
                    attackCooldown = attackCooldown / 6;

                if (isFacingRight)
                    Instantiate(attack, new Vector2(transform.position.x + 1, transform.position.y), Quaternion.Euler(0f, 0f, attackRotation));
                else
                    Instantiate(attack, new Vector2(transform.position.x - 1, transform.position.y), Quaternion.Euler(0f, 0f, attackRotation));

                attackTimer = 0;
                attackCount++;

                if (attackCount == bulletsPerAttack)
                {
                    attackCooldown *= 6;
                    attackCount = 0;
                }
            }
        }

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
                SalarymanController.bossesBeat++;
                SceneManager.LoadScene("Level Select");
            }
        }

        if (collision.gameObject.CompareTag("DefenseAttack") && collision.gameObject.GetComponent<AttackBehaviour>() != null)
        {
            health -= (collision.gameObject.GetComponent<AttackBehaviour>().damage);
            if (health <= 0)
            {
                SalarymanController.bossesBeat++;
                SceneManager.LoadScene("Level Select");
            }
        }
    }
}