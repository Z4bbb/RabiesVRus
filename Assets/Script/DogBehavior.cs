using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DogBehavior : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public Transform player;                // VR camera or player
    public Volume postProcessingVolume;
    private Vignette vignette;

    [Header("Detection Settings")]
    public float detectionRange = 10f;
    public float attackRange = 2f;
    public float moveSpeed = 3f;

    private bool isRunning = false;
    private bool isAttacking = false;
    private bool isReturning = false;
    private bool hasAttacked = false;

    private Vector3 homePosition;
    private Quaternion homeRotation;
    public Transform homePoint;             // optional reference for dog home

    void Start()
    {
        // Animator
        if (animator == null)
            animator = GetComponent<Animator>();

        // Player assignment (persistent VR camera)
        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("MainCamera");
            if (playerObj != null)
                player = playerObj.transform;
        }

        // Post-processing setup
        if (postProcessingVolume != null)
        {
            postProcessingVolume.profile.TryGet(out vignette);
            postProcessingVolume.enabled = false;
        }

        // Home setup: use homePoint if assigned, else current position
        if (homePoint != null)
        {
            homePosition = homePoint.position;
            homeRotation = homePoint.rotation;
        }
        else
        {
            homePosition = transform.position;
            homeRotation = transform.rotation;
        }
    }

    void Update()
    {
        if (player == null) return;
        if (isReturning) return; // prevent Update from interfering during return

        float distance = Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(player.position.x, 0, player.position.z)
        );

        // --- Chase ---
        if (distance <= detectionRange && distance > attackRange)
        {
            if (!isRunning)
                StartRunning();

            MoveTowardsPlayer();
        }
        // --- Attack ---
        else if (distance <= attackRange)
        {
            if (!isAttacking && !hasAttacked)
                StartCoroutine(AttackRoutine());
        }
        // --- Return Home ---
        else
        {
            if (!isReturning && (isRunning || isAttacking))
                StartCoroutine(ReturnHomeRoutine());
        }
    }

    void StartRunning()
    {
        isRunning = true;
        isAttacking = false;
        animator.ResetTrigger("Attack");
        animator.SetBool("IsRunning", true);
    }

    void MoveTowardsPlayer()
    {
        if (!hasAttacked)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0;

            transform.position += direction * moveSpeed * Time.deltaTime;
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        isRunning = false;
        hasAttacked = true;

        animator.SetBool("IsRunning", false);
        animator.SetTrigger("Attack");

        FindObjectOfType<DamageVignette>().OnDogBite();

        if (postProcessingVolume != null && vignette != null)
        {
            postProcessingVolume.enabled = true;
            vignette.active = true;
            vignette.intensity.Override(0.45f);
        }

        yield return new WaitForSeconds(1.5f);

        StartCoroutine(ReturnHomeRoutine());

        var firstAidUI = FindObjectOfType<FirstAidUI>();
        if (firstAidUI != null)
            firstAidUI.ShowFirstAidPanel();
    }

    IEnumerator ReturnHomeRoutine()
    {
        isReturning = true;
        isAttacking = false;
        isRunning = true;

        animator.SetBool("IsRunning", true);

        // Move dog back to home position
        while (Vector3.Distance(transform.position, homePosition) > 0.1f)
        {
            Vector3 direction = (homePosition - transform.position).normalized;
            direction.y = 0;

            transform.position += direction * moveSpeed * Time.deltaTime;
            transform.LookAt(new Vector3(homePosition.x, transform.position.y, homePosition.z));

            yield return null;
        }

        // Snap to exact home position & rotation
        transform.position = homePosition;
        transform.rotation = homeRotation;

        // Stop running animation to transition to Idle
        animator.SetBool("IsRunning", false);
        animator.ResetTrigger("Attack");

        // Optional: wait until Idle0 animation is fully playing before resetting flags
        yield return new WaitUntil(() =>
        {
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            return state.IsName("Idle 0") && state.normalizedTime >= 0.95f;
        });

        isRunning = false;
        isAttacking = false;
        isReturning = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    public void DisableVignette()
    {
        if (postProcessingVolume != null)
        {
            postProcessingVolume.enabled = false;
            if (vignette != null)
                vignette.active = false;
        }
    }
}
