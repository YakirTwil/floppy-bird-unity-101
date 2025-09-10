using UnityEngine;
using UnityEngine.UI;

public class ScoreTextUI : MonoBehaviour
{
    [Header("Digit sprites (index 0..9)")]
    [SerializeField] private Sprite[] digitSprites;

    [Header("Layout")]
    [SerializeField] private float spacing = 40f;   // pixels between digits
    [SerializeField] private bool center = true;    // center around this RectTransform
    [SerializeField] private Vector2 digitSize = new Vector2(64, 64);

    [Header("Optional digit prefab (Image with no sprite)")]
    [SerializeField] private GameObject digitPrefab; // leave null to auto-create Images

    private RectTransform container;
    private int currentScore = -1;

    void Awake()
    {
        container = GetComponent<RectTransform>();
    }

    void OnEnable()
    {
        StartCoroutine(WaitForGameManager());
    }

    void OnDisable()
    {
        if (GameManager.I != null)
            GameManager.I.OnScoreChanged -= HandleScoreChanged;
    }

    private System.Collections.IEnumerator WaitForGameManager()
    {
        while (GameManager.I == null)
            yield return null;

        SetScore(GameManager.I.Score);
        GameManager.I.OnScoreChanged += HandleScoreChanged;
    }

    private void HandleScoreChanged(int newScore)
    {
        SetScore(newScore);
    }

    public void SetScore(int newScore)
    {
        if (newScore < 0) newScore = 0;
        if (newScore == currentScore) return;
        currentScore = newScore;
        Rebuild();
    }

    private void Rebuild()
    {
        // delete previous digits
        for (int i = container.childCount - 1; i >= 0; i--)
            Destroy(container.GetChild(i).gameObject);

        string s = currentScore.ToString();
        float total = spacing * Mathf.Max(0, s.Length - 1);
        float startX = center ? -total * 0.5f : 0f;

        for (int i = 0; i < s.Length; i++)
        {
            int d = s[i] - '0';
            if (d < 0 || d > 9) d = 0;

            GameObject go;

            if (digitPrefab != null)
                go = Instantiate(digitPrefab, container);
            else
            {
                go = new GameObject($"Digit_{i}", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(container, false);
            }

            var rt = go.GetComponent<RectTransform>();
            var img = go.GetComponent<Image>();
            img.sprite = digitSprites[d];
            img.SetNativeSize(); // or override size next line

            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f); // top-center relative to parent
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = digitSize; // comment this if you prefer native size
            rt.anchoredPosition = new Vector2(startX + i * spacing, 0f);
            rt.localScale = Vector3.one;
        }
    }
}
