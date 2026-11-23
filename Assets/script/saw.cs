
using UnityEngine;

public class trap : MonoBehaviour
{
    public float speed = 720f;
    public float moveSpeed = 3f;
    public float moveHeight = 3f;

    private float startY;

    void Start()
    {
        startY = transform.position.y;
    }

    void Update()
    {
        // Rotate continuously
        transform.Rotate(0, 0, speed * Time.deltaTime);

        // Move up and down continuously
        float newY = startY + Mathf.PingPong(Time.time * moveSpeed, moveHeight * 2) - moveHeight;

        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );
    }
}
