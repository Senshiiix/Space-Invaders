using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static int score = 0;

    [SerializeField] private TextMeshProUGUI scoreText;

    private void Awake()
    {
        score = 0;
    }

    private void Update()
    {
        scoreText.text = "Score : " + score;
    }
}