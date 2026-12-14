using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject[] boutons;
    [SerializeField] private GameObject scoreTexte;
    [SerializeField] private string nomScene = "MainMenu";
    private bool isPaused = false;
    private Vector3[] taillesOrigine;

    private void Awake()
    {
        taillesOrigine = new Vector3[boutons.Length];
        for (int i = 0; i < boutons.Length; i++)
        {
            taillesOrigine[i] = boutons[i].transform.localScale;
        }
    }

    private void Start()
    {
        AfficherMenu(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                Reprendre();
            else
                MettreEnPause();
        }
    }

    public void MettreEnPause()
    {
        AfficherMenu(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void Reprendre()
    {
        AfficherMenu(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void RetourMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomScene);
    }

    private void AfficherMenu(bool visible)
    {
        if (scoreTexte != null)
        {
            scoreTexte.SetActive(!visible);
        }

        pausePanel.SetActive(visible);

        for (int i = 0; i < boutons.Length; i++)
        {
            boutons[i].SetActive(visible);

            if (visible)
            {
                boutons[i].transform.SetAsLastSibling();
                boutons[i].transform.localScale = taillesOrigine[i];
            }
        }
    }
}