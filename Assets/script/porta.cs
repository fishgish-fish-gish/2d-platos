using UnityEngine;

public class porta : MonoBehaviour
{
    public Transform previousRoom;
    public Transform nextRoom;
    public cameracontroller cc;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collision.transform.position.x <
                transform.position.x)
            {
                cc.MoveToNewRoom(nextRoom);
            }
            else
            {
                cc.MoveToNewRoom(previousRoom);
            }
        }
    }
}
