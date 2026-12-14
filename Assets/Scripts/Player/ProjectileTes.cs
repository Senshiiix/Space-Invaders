using UnityEngine;

public class ProjectileTest : MonoBehaviour
{
    [SerializeField] private float speed = 10f;

    private void Start()
    {
        Destroy(gameObject, 5f);
    }

    private void FixedUpdate()
    {
        transform.Translate(Vector2.up * speed * Time.fixedDeltaTime);
    }
}
