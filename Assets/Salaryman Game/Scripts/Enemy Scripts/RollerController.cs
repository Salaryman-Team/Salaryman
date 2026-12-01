using Unity.VisualScripting;
using UnityEngine;

public class RollerController : MonoBehaviour
{
    [SerializeField] private int health;
    [SerializeField] public int touchingDamage;
    [SerializeField] public int speedX;
    [SerializeField] public int speedY;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject thing;
    public bool canAttack = false;
    private Rigidbody2D rb;




    //DOES NOT WORK CURRENTLY

    // Will be returning





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        thing.transform.position = new Vector2(transform.position.x + 2, transform.position.y + 1);
        if (!AmIAboutToWalkOffACliff())
        {
            rb.linearVelocity = new Vector2(speedX, speedY).normalized;
            if(AmIAboutToHitAWall())
            {
                int temp = speedX;
                speedX = speedY;
                speedY = temp;
                Debug.Log("Wall");
            }
        }
        else if(AmIAboutToWalkOffACliff())
        {
            speedX = speedX - (speedX * 2);
            speedY = speedY - (speedY * 2);
            int temp = speedX;
            speedX = speedY;
            speedY = temp;
            Debug.Log("Cliff");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Attack"))
        {
            health -= (collision.gameObject.GetComponent<AttackBehaviour>().damage * (player.GetComponent<SalarymanController>().primaryWeaponUpgrade + 1));
            Destroy(collision.gameObject);
            if (health <= 0)
                Destroy(gameObject);
        }
    }

    private bool AmIAboutToWalkOffACliff()
    {
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x + 1, transform.position.y+1), new Vector2(1, -1), float.PositiveInfinity);

        if (hit.collider.gameObject.CompareTag("Ground") && hit.distance < 1f && hit.distance != 0)
            return false;

        return true;
    }
    private bool AmIAboutToHitAWall()
    {
        RaycastHit2D hitX = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y), new Vector2(2, 0), float.PositiveInfinity);
        RaycastHit2D hitY = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y), new Vector2(0, 2), float.PositiveInfinity);

        if (hitX.collider.gameObject.CompareTag("Ground") && hitX.distance < 1f && hitX.distance != 0 ||
            hitY.collider.gameObject.CompareTag("Ground") && hitY.distance < 1f && hitY.distance != 0) 
            return false;

        return true;
    }
}