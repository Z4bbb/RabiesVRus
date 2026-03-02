using UnityEngine;

public class MetaHandInput : MonoBehaviour
{
    public Animator handAnimator;

    void Update()
    {
        // Index trigger (pinch)
        float triggerValue =
            OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger);

        // Grip button
        float gripValue =
            OVRInput.Get(OVRInput.Axis1D.PrimaryHandTrigger);

        handAnimator.SetFloat("Trigger", triggerValue);
        handAnimator.SetFloat("Grip", gripValue);
    }
}
