using UnityEngine;

public class Victoire : MonoBehaviour
{
    [SerializeField] private Transform ennemis;
    [SerializeField] private GameObject texteVictoire;
    [SerializeField] private GameObject fondSombre;

    private bool partieGagnee = false;

    private void Start()
    {
        texteVictoire.SetActive(false);
    }

    private void Update()
    {
        if (!partieGagnee && ennemis.childCount == 0)
        {
            partieGagnee = true;
            Time.timeScale = 0f;
            fondSombre.SetActive(true);
            texteVictoire.SetActive(true);
        }
    }
}