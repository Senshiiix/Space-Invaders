using UnityEngine;

public class EnnemyCreation : MonoBehaviour
{
    [SerializeField] private GameObject ennemyPrefab;

    [SerializeField] private int lignes = 3;
    [SerializeField] private int colonnes = 5;

    [SerializeField] private float espacementX = 1.5f;
    [SerializeField] private float espacementY = 1.2f;

    private void Start()
    {
        CreerGrille();
    }

    private void CreerGrille()
    {
        for (int ligne = 0; ligne < lignes; ligne++)
        {
            for (int colonne = 0; colonne < colonnes; colonne++)
            {
                CreerEnnemi(ligne, colonne);
            }
        }
    }

    private void CreerEnnemi(int ligne, int colonne)
    {
        Vector3 position = CalculerPosition(ligne, colonne);
        Instantiate(ennemyPrefab, position, ennemyPrefab.transform.rotation, transform);
    }

    private Vector3 CalculerPosition(int ligne, int colonne)
    {
        float largeurGrille = (colonnes - 1) * espacementX;
        float x = colonne * espacementX - largeurGrille / 2f;
        float y = -ligne * espacementY;
        return transform.position + new Vector3(x, y, 0f);
    }
}