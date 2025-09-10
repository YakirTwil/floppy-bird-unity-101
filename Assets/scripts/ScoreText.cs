using TMPro;
using UnityEngine;

public class ScoreText : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;

    void OnEnable()
    {
        StartCoroutine(WaitForGameManager());
    }

    private System.Collections.IEnumerator WaitForGameManager()
    {
        // Wait until GameManager.I is available
        while (GameManager.I == null)
            yield return null;

        scoreText.text = GameManager.I.Score.ToString();
        GameManager.I.OnScoreChanged += HandleScoreChanged;
    }

    void OnDisable()
    {
        if (GameManager.I != null)
            GameManager.I.OnScoreChanged -= HandleScoreChanged;
    }

    private void HandleScoreChanged(int newScore)
    {
        scoreText.text = newScore.ToString();
        // (Optional) add a little punch animation here
        // StartCoroutine(Punch());
    }
}
