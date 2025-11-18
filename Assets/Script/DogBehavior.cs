using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DogBehavior : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public Transform player;
    public Volume postProcessingVolume;
    private Vignette vignette;

    [Header("Detection Settings")]
    public float detectionRange = 10f;
    public float attackRange = 2f;
    public float moveSpeed = 3f;

    private bool isRunning = false;
    private bool isAttacking = false;
    private bool isReturning = false;
    private Vector3 homePosition;
    private bool hasAttacked = false;
    private Quaternion homeRotation; // 🟢 original rotation



    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (player == null && GameObject.FindWithTag("Player"))
            player = GameObject.FindWithTag("Player").transform;

        if (postProcessingVolume != null)
        {
            postProcessingVolume.profile.TryGet(out vignette);
            postProcessingVolume.enabled = false;
        }

        homePosition = transform.position;
        homeRotation = transform.rotation; // 🟢 save original rotation
    }

    void Update()
    {
        if (player == null) return;
        if (isReturning) return; // 🟢 prevent chasing while returning

        float distance = Vector3.Distance(transform.position, player.position);

        // 🟢 Chase
        if (distance <= detectionRange && distance > attackRange)
        {
            if (!isRunning)
                StartRunning();

            MoveTowardsPlayer();
        }
        // 🔴 Attack
        else if (distance <= attackRange)
        {
            if (!isAttacking && !hasAttacked)
                StartCoroutine(AttackRoutine());
        }
        // ⚪ Idle
        else
        {
             // ReturnToIdle();
            if (isRunning || isAttacking)
                ReturnHomeRoutine(); 
        }
    }

    void StartRunning()
    {
        isRunning = true;
        isAttacking = false;
        animator.ResetTrigger("Attack");
        animator.SetBool("IsRunning", true);
        Debug.Log("[DogTest] -> Running");
    }

    void MoveTowardsPlayer()
    {
        if(!hasAttacked){
            Vector3 direction = (player.position - transform.position).normalized;
            direction.y = 0;
            transform.position += direction * moveSpeed * Time.deltaTime;
            transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        }
    }

    IEnumerator AttackRoutine()
    {
        Debug.Log("[DogTest] -> Attack");
        isAttacking = true;
        isRunning = false;
        hasAttacked = true;

        animator.SetBool("IsRunning", false);
        animator.SetTrigger("Attack");

        // Enable vignette
        if (postProcessingVolume != null)
        {
            postProcessingVolume.enabled = true;
            if (vignette != null)
            {
                vignette.active = true;
                vignette.intensity.Override(0.45f);
            }
        }

        yield return new WaitForSeconds(1.5f);

        // Disable vignette after attack
        // if (postProcessingVolume != null)
        //     postProcessingVolume.enabled = false;

        // 🟢 Start return animation
        StartCoroutine(ReturnHomeRoutine());
        FindObjectOfType<FirstAidUI>().ShowFirstAidPanel();
    }

    IEnumerator ReturnHomeRoutine()
    {
        Debug.Log("[DogTest] -> Returning Home");
        isReturning = true;
        isAttacking = false;

        animator.SetBool("IsRunning", true); // ✅ trigger run animation

        while (Vector3.Distance(transform.position, homePosition) > 0.1f)
        {
            Vector3 direction = (homePosition - transform.position).normalized;
            direction.y = 0;
            transform.position += direction * moveSpeed * Time.deltaTime;
            transform.LookAt(new Vector3(homePosition.x, transform.position.y, homePosition.z));
            yield return null;
        }

        // ✅ Arrived home: stop running and transition to Idle
        animator.SetBool("IsRunning", false);
        transform.rotation = homeRotation; // 🟢 face original direction
        isReturning = false;
        // hasAttacked = false;  // ready to attack next time
        Debug.Log("[DogTest] -> Back at home (Idle)");
    }


    void ReturnToIdle()
    {
        isRunning = false;
        isAttacking = false;
        animator.ResetTrigger("Attack");
        animator.SetBool("IsRunning", false);
        Debug.Log("[DogTest] -> Idle");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
