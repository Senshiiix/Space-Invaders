using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] private int healthValueMax = 1;
    [SerializeField] private int healthValue;
    [SerializeField] private int points = 0; 

    private void Start()
    {
        healthValue = healthValueMax;
    }

    public void TakeDamage(int damageValue)
    {
        healthValue -= damageValue;

        if (healthValue <= 0)
        {
            ScoreManager.score += points;

            if (CompareTag("Player"))
            {
                GameOver.ArreterLeJeu();
            }

            Destroy(gameObject);
        }
    }
}