using System;
using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // --- Singleton ---
    public static GameManager I { get; private set; }

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        // Uncomment if you want it across scenes:
        // DontDestroyOnLoad(gameObject);

        cam = Camera.main ? Camera.main : FindFirstObjectByType<Camera>();
        if (!cam) Debug.LogError("GameManager: No Camera found.");
        if (!pipePrefab) Debug.LogError("GameManager: Assign a PipePair prefab.");

        // Set initial game state   
        state = gameState.Waiting;

    }

    [SerializeField] public gameState state;

    [Header("What to spawn")]
    public PipePair pipePrefab;
    [SerializeField] public GameObject birdPrefab;

    [Header("Timing")]
    public float firstDelay = 1.0f;
    [Min(0.1f)] public float spawnEvery = 1.2f;

    [Header("Placement")]
    public float spawnOffset = 1.0f; // beyond camera-right
    public float minY = -1.5f;
    public float maxY = 2.0f;
    [Min(1f)] public float pipeGap = 2.4f;

    [SerializeField] private int gameScore = 0;
    public int Score { get { return gameScore; } }
    public void SetScore(int newScore)
    {
        gameScore = newScore;
        if (OnScoreChanged != null)
            OnScoreChanged(gameScore);
    }

    public event Action<int> OnScoreChanged;

    Camera cam;
    Coroutine loop;

    public void setGameStateWaiting()
    {
        restartGame();
        gameScore = 0;
        state = gameState.Waiting;

    }

    void OnEnable() { loop = StartCoroutine(SpawnLoop()); }
    void OnDisable() { if (loop != null) StopCoroutine(loop); }

    void Start()
    {
        // Optional: Initialize bird or other game objects here
        if (birdPrefab)
        {
            var bird = Instantiate(birdPrefab);
            // Set up bird properties if needed
        }
        state = gameState.Waiting; // Reset state on start
    }

    void Update()
    {
        if (state == gameState.GameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                // Reset the game
                restartGame();
                // Optionally reset score or other game state
                gameScore = 0;
            }
            return; // Skip further updates if game is over
        }

        // Example: toggle game state with spacebar
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (state == gameState.Waiting)
            {
                state = gameState.Playing;
            }
            // No further state changes on space; only external logic should set GameOver
        }
    }

    void OnDestroy()
    {
        if (I == this) I = null; // Clear the singleton reference
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(firstDelay);
        var wait = new WaitForSeconds(spawnEvery);
        while (true)
        {
            if (state == gameState.Playing)
            {
                SpawnOne();
            }
            yield return wait;
        }
    }

    public void restartGame()
    {
    // Resume the game
    Time.timeScale = 1f;
    // Set state to Waiting
    state = gameState.Waiting;

        // Destroy all pipes

        var pipes = FindObjectsByType<PipePair>(FindObjectsSortMode.None);
        foreach (var pipe in pipes)
        {
            Destroy(pipe.gameObject);
        }

        // Destroy the bird if it exists
        var bird = FindFirstObjectByType<MoveBird>();
        if (bird)
        {
            Destroy(bird.gameObject);
        }

        // Recreate the bird
        if (birdPrefab)
        {
            Instantiate(birdPrefab);
        }
    }

    void SpawnOne()
    {
    if (!pipePrefab) return;

    float lo = Mathf.Min(minY, maxY);
    float hi = Mathf.Max(minY, maxY);
    float y = UnityEngine.Random.Range(lo, hi);

    // Use a fixed X position for spawning pipes
    float x = spawnOffset; // You can set spawnOffset in the inspector, e.g., 5f

    var pipe = Instantiate(pipePrefab);
    pipe.gap = pipeGap;
    pipe.transform.position = new Vector3(x, 0f, 0f);
    pipe.SetCenterY(y);
    // Movement + cleanup handled by components on the prefab itself.
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        var c = Camera.main ? Camera.main : FindFirstObjectByType<Camera>();
        if (!c) return;
        float right = c.transform.position.x + c.orthographicSize * c.aspect + spawnOffset;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(new Vector3(right, -100, 0), new Vector3(right, 100, 0));
    }
#endif
}
