using UnityEngine;

public class cameracontroller : MonoBehaviour
{
    private float speed = 0.2f;
    private float currentPosX;
    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        currentPosX = transform.position.x;
    }

    void Update()
    {
        Vector3 target = new Vector3(
            currentPosX,
            transform.position.y,
            transform.position.z
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            target,
            ref velocity,
            speed
        );
    }

    public void MoveToNewRoom(Transform newRoom)
    {
        if (newRoom != null)
        {
            currentPosX = newRoom.position.x + 4;
        }
    }
}