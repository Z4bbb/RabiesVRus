using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class XRButtonAnimator : MonoBehaviour
{
    public Animator buttonAnimator;

    void Awake()
    {
        if (buttonAnimator == null)
            buttonAnimator = GetComponent<Animator>();

        // Hook XR Interactable events
        var interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();
        if (interactable != null)
        {
            interactable.selectEntered.AddListener(OnPress);
        }
    }

    void OnPress(SelectEnterEventArgs args)
    {
        Debug.Log("[XRButtonAnimator] Button pressed!");
        if (buttonAnimator != null)
            buttonAnimator.SetTrigger("Press");
    }
}
