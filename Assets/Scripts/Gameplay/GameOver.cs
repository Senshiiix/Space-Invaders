using UnityEngine;

public class GameOver : MonoBehaviour
{
    [SerializeField] private GameObject texteGameOver;
    [SerializeField] private GameObject fondSombre;
    [SerializeField] private Transform player;
    [SerializeField] private Transform ennemis;

    private static GameOver instance;
    private bool partieFinie = false;

    private void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
        texteGameOver.SetActive(false);
        fondSombre.SetActive(false);
    }

    private void Update()
    {
        if (partieFinie || player == null)
        {
            return;
        }

        foreach (Transform ennemi in ennemis)
        {
            if (ennemi.position.y <= player.position.y)
            {
                ArreterLeJeu();
                return;
            }
        }
    }

    public static void ArreterLeJeu()
    {
        if (instance.partieFinie)
        {
            return;
        }

        instance.partieFinie = true;
        Time.timeScale = 0f;
        instance.fondSombre.SetActive(true);
        instance.texteGameOver.SetActive(true);
    }
}