using UnityEngine;

public class ABC_StartTrigger : MonoBehaviour
{
    [Tooltip("Drag the GameObject that has AnimalBiteCenterSequence on it")]
    public AnimalBiteCenterSequence sequence;

    bool hasStarted = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter by: " + other.name);

        Transform root = other.transform.root;

        // Check if the root object is tagged Player (Camera Rig)
        if (root.CompareTag("Player"))
        {
            if (hasStarted)
            {
                Debug.Log("Sequence already started — ignoring.");
                return;
            }

            if (sequence == null)
            {
                Debug.LogError("ABC_StartTrigger: Sequence reference not assigned!");
                return;
            }

            hasStarted = true;

            Debug.Log("Player XR Rig detected — STARTING SEQUENCE.");
            sequence.StartSequenceExternally();
        }
        else
        {
            Debug.Log("Collider not part of player, ignoring.");
        }
    }
}
