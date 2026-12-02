using UnityEngine;

public class BriefcaseBehaviour : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private int maxBounces = 3;
    [SerializeField] private float speed = 1.0f;
    private int bounces = 0;
    private Vector2 velocity;
    [SerializeField] public int damage = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = transform.right * speed * Time.deltaTime;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Balls");
        velocity = rb.linearVelocity;

        if (bounces >= maxBounces)
        {

        }

        Vector2 normal = collision.contacts[0].normal;

        float speedStore = velocity.magnitude;
        Vector2 newDirection = Vector2.Reflect(velocity, normal);

        rb.linearVelocity = newDirection * 0.01f;
        transform.forward = newDirection;

        bounces++;
    }

}
