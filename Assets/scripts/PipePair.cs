using UnityEngine;

public class PipePair : MonoBehaviour
{
    [SerializeField] public GameObject topPipe;
    [SerializeField] public GameObject bottomPipe;
    [SerializeField] public GameObject scoreZone;
    [SerializeField] public float gap = 2.4f;

    public void SetCenterY(float y)
    {
        topPipe.transform.localPosition = new Vector3(0, gap * 0.5f + y, 0);
        bottomPipe.transform.localPosition = new Vector3(0, -gap * 0.5f + y, 0);
        scoreZone.transform.localPosition =  new Vector3(0, y, 0);
        scoreZone.transform.localScale = new Vector3(0.1f, gap, 0);
    }
}
