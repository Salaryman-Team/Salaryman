using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HRController : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] private int attackCooldown;
    [SerializeField] public int touchingDamage;
    [SerializeField] public int bulletsPerAttack = 3;
    [SerializeField] private GameObject attack;
    [SerializeField] private GameObject player;
    private LineRenderer lineRenderer;
    public bool canAttack = false;
    public bool canTeleport = false;
    private int attackTimer = 20000;
    private int attackCount = 0;
    private float attackRotation = 0;
    private bool isFacingRight = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        flip();
    }

    // Update is called once per frame
    void Update()
    {
        if(!canAttack)
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, transform.position);
        }
        if (canAttack)
        {
            lineRenderer.SetPosition(0, player.transform.position);
            lineRenderer.SetPosition(1, transform.position);
            if (attackTimer >= attackCooldown)
            {
                canTeleport = true;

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

    private void flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}