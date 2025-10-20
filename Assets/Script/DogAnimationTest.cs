using System.Collections;
using UnityEngine;

public class DogAnimationSequenceTest : MonoBehaviour
{
    public Animator animator;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        StartCoroutine(AnimationTestRoutine());
    }

    IEnumerator AnimationTestRoutine()
    {
        Debug.Log("[DogTest] Starting in Idle...");
        yield return new WaitForSeconds(2f);

        // 1️⃣ Start running
        Debug.Log("[DogTest] -> RunStart + Run");
        animator.SetBool("IsRunning", true);

        yield return new WaitForSeconds(3f);

        // 2️⃣ Attack
        Debug.Log("[DogTest] -> Attack");
        animator.SetTrigger("Attack");
        animator.SetBool("IsRunning", false);

        yield return new WaitForSeconds(3f);

        // 3️⃣ Return to Idle
        Debug.Log("[DogTest] -> Back to Idle");
        animator.SetBool("IsRunning", false);
    }
}
