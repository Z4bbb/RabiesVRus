using UnityEngine;

public class FollowPlayerUI : MonoBehaviour
{
    public float distance = 2f;
    public float heightOffset = -0.1f;
    public float followSpeed = 3f; // Lower = slower / smoother

    private Transform playerCamera;
    private bool initialized = false;

    void Update()
    {
        if (playerCamera == null)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                playerCamera = cam.transform;
                initialized = true;

                // Optional: start the panel slightly below / behind original position
                transform.position += Vector3.down * 0.5f;
            }
            else return;
        }

        if (!initialized) return;

        // Desired position in front of player
        Vector3 forward = playerCamera.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 targetPos = playerCamera.position + forward * distance + Vector3.up * heightOffset;

        // Smooth movement using Lerp
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);

        // Smooth rotation
        Vector3 lookDir = transform.position - playerCamera.position;
        lookDir.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * followSpeed);
    }
}