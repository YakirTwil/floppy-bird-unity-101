using UnityEngine;

public class PipeMover : MonoBehaviour
{
    [Tooltip("Units per second to the left")]
    public float speed = 2.5f;
    public bool useUnscaledTime = false;

    void Update()
    {
        if (GameManager.I != null && GameManager.I.state == gameState.GameOver)
            return;
        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        transform.position += Vector3.left * speed * dt;
    }
}
