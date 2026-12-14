using UnityEngine;
public class MenuShipAuto : MonoBehaviour
{
    public GameObject Projectile;
    public float vitesse = 2f;
    public float largeur = 5f;

    void Start()
    {
        Invoke("Tirer", 1f);
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * vitesse) * largeur;
        transform.position = new Vector3(x, transform.position.y, 0);
    }

    void Tirer()
    {
        GameObject tir = Instantiate(Projectile, transform.position, Quaternion.identity);
        Destroy(tir, 3f);

        Invoke("Tirer", Random.Range(0.5f, 2f));
    }
}

