using System.Collections;
using UnityEngine;

public class DogBehavior : MonoBehaviour
{
    [Header("References")]
    public Animator animator;
    public Transform player;

    [Header("Detection Settings")]
    public float detectionRange = 10f;
    public float attackRange = 2f;
    public float moveSpeed = 3f;

    private bool isRunning = false;
    private bool isAttacking = false;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (player == null && GameObject.FindWithTag("Player"))
            player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null)
        {
            Debug.Log("No player assigned.");
            return;
        }

        Debug.Log("There is player assigned.");
        float distance = Vector3.Distance(transform.position, player.position);
        Debug.Log("distance to player: " + distance);
        // 🟢 Player detected in range (start chasing)
        if (distance <= detectionRange && distance > attackRange)
        {
            if (!isRunning)
                StartRunning();

            MoveTowardsPlayer();
        }
        // 🔴 Player close enough (attack)
        else if (distance <= attackRange)
        {
            if (!isAttacking)
                StartCoroutine(AttackRoutine());
        }
        // ⚪ Player out of range (idle)
        else
        {
            if (isRunning || isAttacking)
                ReturnToIdle();
        }
    }

    void StartRunning()
    {
        Debug.Log("[DogTest] -> Running");
        isRunning = true;
        isAttacking = false;
        animator.ResetTrigger("Attack");
        animator.SetBool("IsRunning", true);
    }

    void MoveTowardsPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0; // prevent tilting upward/downward

        transform.position += direction * moveSpeed * Time.deltaTime;
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
    }

    IEnumerator AttackRoutine()
    {
        Debug.Log("[DogTest] -> Attack");
        isAttacking = true;
        isRunning = false;

        animator.SetBool("IsRunning", false);
        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(1.5f); // ⏳ wait for attack animation to play
        ReturnToIdle();
    }

    void ReturnToIdle()
    {
        Debug.Log("[DogTest] -> Idle");
        isRunning = false;
        isAttacking = false;

        animator.ResetTrigger("Attack");
        animator.SetBool("IsRunning", false);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
