using UnityEngine;

public class canvasManager : MonoBehaviour
{
    public static canvasManager I { get; private set; }

    [SerializeField]public GameObject waitingUI;
    [SerializeField]public GameObject playingUI;
    //[SerializeField]public GameObject pausedUI;
    [SerializeField]public GameObject gameOverUI;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        // Uncomment if you want it across scenes:
        // DontDestroyOnLoad(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.I == null) return;
        switch (GameManager.I.state)
        {
            case gameState.Waiting:
                waitingUI.SetActive(true);
                playingUI.SetActive(false);
                //pausedUI.SetActive(false);
                gameOverUI.SetActive(false);
                break;
            case gameState.Playing:
                waitingUI.SetActive(false);
                playingUI.SetActive(true);
                //pausedUI.SetActive(false);
                gameOverUI.SetActive(false);
                break;
            case gameState.Paused:
                waitingUI.SetActive(false);
                playingUI.SetActive(false);
                //pausedUI.SetActive(true);
                gameOverUI.SetActive(false);
                break;
            case gameState.GameOver:
                waitingUI.SetActive(false);
                playingUI.SetActive(false);
                //pausedUI.SetActive(false);
                gameOverUI.SetActive(true);
                break;
        }
    }
}
