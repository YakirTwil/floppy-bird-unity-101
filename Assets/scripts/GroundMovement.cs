using UnityEngine;

public class GroundMovement : MonoBehaviour
{
    [Tooltip("Units per second to the left")]
    public float speed = 1f;

    [SerializeField] private Transform firstGround;
    [SerializeField] private Transform secondGround;
    private float groundWidth;

    float tileWidth;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
        if (firstGround == null || secondGround == null)
        {
            Debug.LogError("GroundMovement: firstGround and secondGround must be assigned.");
            enabled = false;
            return;
        }
        var sr = firstGround.GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            Debug.LogError("GroundMovement: firstGround must have a SpriteRenderer.");
            enabled = false;
            return;
        }
        groundWidth = sr.bounds.size.x;
    }

    void Update()
    {
        if (firstGround == null || secondGround == null) return;
        if (GameManager.I != null && GameManager.I.state == gameState.GameOver)
            return;

        firstGround.position += Vector3.left * speed * Time.deltaTime;
        secondGround.position += Vector3.left * speed * Time.deltaTime;

        float camLeft = cam.transform.position.x - cam.orthographicSize * cam.aspect;

        // If a ground piece is fully left of the camera, move it to the right of the other
        if (firstGround.position.x + groundWidth * 0.5f < camLeft)
        {
            float newX = secondGround.position.x + groundWidth;
            firstGround.position = new Vector3(newX, firstGround.position.y, firstGround.position.z);
            // Swap references
            var temp = firstGround;
            firstGround = secondGround;
            secondGround = temp;
        }
    }
}