using UnityEngine;

public class GameOver : MonoBehaviour
{
    [SerializeField] private GameObject texteGameOver;

    private static GameOver instance;

    private void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
        texteGameOver.SetActive(false);
    }

    public static void ArreterLeJeu()
    {
        Time.timeScale = 0f;
        instance.texteGameOver.SetActive(true);
    }
}
