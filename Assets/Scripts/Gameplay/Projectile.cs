using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 10;
    [SerializeField] private Vector2 direction = Vector2.up;
    [SerializeField] private string tagCible = "Ennemy";
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private float dureeExplosion = 0.5f;
    [SerializeField] private float dureeDeVie = 5f;

    private void Start()
    {
        Destroy(gameObject, dureeDeVie); // Détruit le tir après 5s s'il ne touche rien

        GetComponent<Collider2D>().isTrigger = true;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Touché : " + other.gameObject.name + " / tag : " + other.tag + " / cible : " + tagCible);

        if (!other.CompareTag(tagCible))
        {
            return;
        }

        HealthComponent health = other.GetComponentInParent<HealthComponent>();

        if (health != null)
        {
            Exploser(other.transform.position);
            health.TakeDamage(damage);
        }
        else
        {
            Debug.LogWarning("Pas de HealthComponent sur " + other.gameObject.name);
        }

        Destroy(gameObject); // Détruit le projectile immédiatement à l'impact
    }

    private void Exploser(Vector3 position)
    {
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, position, Quaternion.identity);
            Destroy(explosion, dureeExplosion);
        }
        else
        {
            Debug.LogWarning("Explosion Prefab est vide dans l'Inspector du Projectile !");
        }
    }
}