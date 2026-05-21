using UnityEngine;

public class MovingCrate : MonoBehaviour
{
    public float speed = 2f;
    public float moveDistance = 3f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.position = startPos + Vector3.right * Mathf.Sin(Time.time * speed) * moveDistance;
    }
}
