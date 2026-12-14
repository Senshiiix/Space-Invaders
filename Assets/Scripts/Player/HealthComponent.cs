using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] private int healthValueMax = 100;
    [SerializeField] private int healthValue;

    private void Start()
    {
        healthValue = healthValueMax;
    }

    public void TakeDamage(int damageValue)
    {
        healthValue -= damageValue;

        if (healthValue <= 0)
        {
            Destroy(gameObject);
        }
    }
}