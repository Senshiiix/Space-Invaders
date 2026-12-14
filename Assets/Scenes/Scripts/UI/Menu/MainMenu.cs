using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string SceneJeu = "SpaceInvader";

    public void Jouer()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneJeu);
    }

    public void Quitter()
    {
        Application.Quit();

    }
}
