using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 10;

    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float dureeExplosion = 0.5f;
    [SerializeField] private Vector2 direction = Vector2.up;

    private void Start()
    {
        Destroy(gameObject, 0.6f);

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = direction.normalized * speed;
    }

    private void FixedUpdate()
    {
        transform.Translate(Vector2.up * speed * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HealthComponent health = collision.gameObject.GetComponent<HealthComponent>();

        if (health != null)
        {
            Exploser(collision.transform.position);
            health.TakeDamage(damage);
        }

        Destroy(gameObject); 
    }

    private void Exploser(Vector3 position)
    {
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, position, Quaternion.identity);
            Destroy(explosion, dureeExplosion);
        }
    }
}