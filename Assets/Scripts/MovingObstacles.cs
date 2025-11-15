using UnityEngine;

public class MovingObstacles : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 3f;
    public Vector3 direction = Vector3.right;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.position = startPos + direction * Mathf.Sin(Time.time * speed) * distance;
    }
}
