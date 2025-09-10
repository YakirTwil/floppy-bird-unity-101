using UnityEngine;

[ExecuteAlways]
public class TileChildrenHorizontally : MonoBehaviour
{
    public float overlap = 0.01f; // hide seams
    void OnEnable() => Arrange();
    void OnValidate() => Arrange();

    void Arrange()
    {
        if (transform.childCount == 0) return;
        var first = transform.GetChild(0).GetComponent<SpriteRenderer>();
        if (!first) return;

        float w = first.bounds.size.x - overlap;
        float y = transform.GetChild(0).position.y;

        for (int i = 0; i < transform.childCount; i++)
        {
            var t = transform.GetChild(i);
            t.position = new Vector3(transform.position.x + i * w, y, t.position.z);
        }
    }
}
