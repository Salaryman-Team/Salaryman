using Unity.VisualScripting;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    [SerializeField] private float intialForce = 10000;
    [SerializeField] private int explosionTime;
    [SerializeField] private GameObject explosion;
    Rigidbody2D rb;
    private int explosionCount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * intialForce;
    }

    // Update is called once per frame
    void Update()
    {
        if (explosionCount >= explosionTime)
        {
            Instantiate(explosion, gameObject.transform);
            Destroy(gameObject);
        }
        explosionCount++;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!(collision.gameObject.CompareTag("Attack") || collision.gameObject.CompareTag("Player")))
        {
            rb.gravityScale = 0;
            rb.linearVelocity = Vector2.zero;
            rb.freezeRotation = true;
            Instantiate(explosion, gameObject.transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!(collision.gameObject.CompareTag("Attack") || collision.gameObject.CompareTag("Player")))
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
