using UnityEngine;

public class saw : MonoBehaviour
{
    public float speed = 720f;
    public Transform Room1;

    private cameracontroller cameraController;
    private Animator guyAnimator;

    private bool hasTriggered = false;

    

    void Update()
    {
        // Rotate the saw
        transform.Rotate(0, 0, speed * Time.deltaTime);
    }

    
}