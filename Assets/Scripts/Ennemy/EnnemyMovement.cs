using UnityEngine;

public class EnnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float descente = 0.5f;
    [SerializeField] private float limiteGauche = -8f;
    [SerializeField] private float limiteDroite = 8f;
    private int direction = 1; 

    private void Update()
    {
        Deplacer();

        if (ToucheUnBord())
        {
            ChangerDeDirection();
        }
    }

    private void Deplacer()
    {
        transform.position += Vector3.right * direction * speed * Time.deltaTime;
    }

    private bool ToucheUnBord()
    {
        foreach (Transform ennemi in transform)
        {
            if (direction == 1 && ennemi.position.x >= limiteDroite)
                return true;

            if (direction == -1 && ennemi.position.x <= limiteGauche)
                return true;
        }
        return false;
    }

    private void ChangerDeDirection()
    {
        direction *= -1;
        transform.position += Vector3.down * descente;
    }
}