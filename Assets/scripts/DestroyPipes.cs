using UnityEngine;

public class DestroyWhenPastLeft : MonoBehaviour
{
    public float margin = 1f;

    Camera cam;
    SpriteRenderer[] srs;

    void Awake()
    {
        cam = Camera.main ? Camera.main : FindFirstObjectByType<Camera>();
        srs = GetComponentsInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (srs == null || srs.Length == 0 || !cam) return;

        // rightmost edge of the pair
        float rightEdge = float.MinValue;
        foreach (var sr in srs)
            if (sr && sr.bounds.max.x > rightEdge) rightEdge = sr.bounds.max.x;

        float camLeft = cam.transform.position.x - cam.orthographicSize * cam.aspect;
        if (rightEdge < camLeft - margin)
            Destroy(gameObject);
    }
}