using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Animator doorAnimator;
    public Transform doorCenter;   // Empty GameObject at your door’s center
    public float openDistance = 5f;

    Transform playerHead;

    void Start()
    {
        // Use the VR camera (player's head)
        playerHead = Camera.main.transform; 
    }

    void Update()
    {
        if (playerHead == null || doorAnimator == null || doorCenter == null) return;

        // Calculate distance from the player's head to the door
        float distance = Vector3.Distance(playerHead.position, doorCenter.position);
        // Debug.Log($"Distance: {distance}");

        bool near = distance <= openDistance;

        if (doorAnimator.GetBool("Near") != near)
        {
            doorAnimator.SetBool("Near", near);
            Debug.Log($"Set Near to: {near}");
        }
    }
}
