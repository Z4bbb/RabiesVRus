using UnityEngine;

public class LoopWalk : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Transform target;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        target = pointB;

        anim.Play("Walking"); // must match EXACT state name in Animator
    }

    void Update()
    {
        // Play walk animation if not already playing
        if (!anim.GetCurrentAnimatorStateInfo(0).IsName("Walking"))
        {
            anim.Play("Walking");
        }

        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.1f)
        {
            target = (target == pointA) ? pointB : pointA;
            transform.LookAt(target.position);
        }
    }
}
