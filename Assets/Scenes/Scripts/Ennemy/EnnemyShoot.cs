using UnityEngine;

public class EnnemyShoot : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float delaiEntreTirs = 0.8f;
    [SerializeField] private int nombreDeTireurs = 3;
    [SerializeField] private float decalage = 0.8f;

    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= delaiEntreTirs)
        {
            for (int i = 0; i < nombreDeTireurs; i++)
            {
                Tirer();
            }
            timer = 0f;
        }
    }

    private void Tirer()
    {
        if (transform.childCount == 0)
        {
            return;
        }

        int index = Random.Range(0, transform.childCount);
        Transform ennemi = transform.GetChild(index);

        Vector3 position = ennemi.position + Vector3.down * decalage;
        Instantiate(projectilePrefab, position, Quaternion.identity);
    }
}