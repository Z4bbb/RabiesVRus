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



    // void Start()
    // {
    //     if (animator == null)
    //         animator = GetComponent<Animator>();

    //     if (player == null && GameObject.FindWithTag("Player"))
    //         player = GameObject.FindWithTag("Player").transform;

    //     if (postProcessingVolume != null)
    //     {
    //         postProcessingVolume.profile.TryGet(out vignette);
    //         postProcessingVolume.enabled = false;
    //     }

    //     homePosition = transform.position;
    //     homeRotation = transform.rotation; // 🟢 save original rotation
    // }
    void Awake()
    {
        // --- Player assignment
        if (player == null)
        {
            // Try finding by tag first
            GameObject playerObj = GameObject.FindWithTag("MainCamera");

            if (playerObj != null)
            {
                player = playerObj.transform;
                Debug.Log("[DogTest] Player assigned by tag.");
            }
            else
            {
                // If not found, look for persistent OVRCameraRig
                GameObject cameraRig = GameObject.Find("[BuildingBlock] Camera Rig"); // root of your persistent camera
                if (cameraRig != null)
                {
                    Transform centerEye = cameraRig.transform.Find("TrackingSpace/CenterEyeAnchor");
                    if (centerEye != null)
                    {
                        player = centerEye;
                        Debug.Log("[DogTest] Player assigned to persistent camera CenterEyeAnchor.");
                    }
                    else
                    {
                        Debug.LogWarning("[DogTest] CenterEyeAnchor not found in OVRCameraRig.");
                    }
                }
                else
                {
                    Debug.LogWarning("[DogTest] OVRCameraRig not found in scene.");
                }
            }
        }
        // --- Post-processing setup
        if (player != null)
        {
            // Try getting a Volume on the camera parent
            Camera cam = player.GetComponentInParent<Camera>();
            if (cam == null)
            {
                Debug.LogWarning("[DogTest] No camera found in parent hierarchy.");
                return;
            }

            if (postProcessingVolume == null)
            {
                postProcessingVolume = cam.GetComponent<Volume>();

                // If no Volume exists, create one
                if (postProcessingVolume == null)
                {
                    postProcessingVolume = cam.gameObject.AddComponent<Volume>();
                    postProcessingVolume.isGlobal = true;
                    postProcessingVolume.priority = 10;

                    postProcessingVolume.profile = ScriptableObject.CreateInstance<VolumeProfile>();
                }
            }

            // --- Get the Vignette override from the VolumeProfile
            if (postProcessingVolume.profile != null)
            {
                if (!postProcessingVolume.profile.TryGet<Vignette>(out vignette))
                {
                    // If not found, create a new Vignette override
                    vignette = postProcessingVolume.profile.Add<Vignette>();
                }

                vignette.active = false;       // start disabled
                vignette.intensity.Override(0f);
                Debug.Log("[DogTest] Vignette initialized successfully.");
            }
            else
            {
                Debug.LogWarning("[DogTest] PostProcessingVolume has no profile.");
            }
        }
        else
        {
            Debug.LogWarning("[DogTest] Player not assigned, skipping post-processing setup.");
        }
    }


    void Update()
    {
        if (player == null) return;
        if (isReturning) return; // 🟢 prevent chasing while returning

        Vector3 flatDogPos = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 flatPlayerPos = new Vector3(player.position.x, 0, player.position.z);

        float distance = Vector3.Distance(flatDogPos, flatPlayerPos);
        // float distance = Vector3.Distance(transform.position, player.position);
        // --- Debug the distance
        Debug.Log("[DogTest] Distance to player: " + distance);

        // 🟢 Chase
        if (distance <= detectionRange && distance > attackRange)
        {
            Debug.LogWarning("Chasing Player");
            if (!isRunning)
                StartRunning();

            MoveTowardsPlayer();
        }
        // 🔴 Attack
        else if (distance <= attackRange)
        {
            Debug.LogWarning("Attacking Player");
            if (!isAttacking && !hasAttacked)
                StartCoroutine(AttackRoutine());
        }
        // ⚪ Idle
        else
        {
            Debug.LogWarning("Returning Home / Idling");
             // ReturnToIdle();
            if (isRunning || isAttacking)
                ReturnHomeRoutine(); 
        }
    }

    void StartRunning()
    {
        Debug.LogWarning("Starting to Run");
        isRunning = true;
        isAttacking = false;
        animator.ResetTrigger("Attack");
        animator.SetBool("IsRunning", true);
        Debug.Log("[DogTest] -> Running");
    }

    void MoveTowardsPlayer()
    {
        Debug.LogWarning("Moving Towards Player");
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

        FindObjectOfType<DamageVignette>().OnDogBite();


        // Enable vignette
        if (postProcessingVolume != null)
        {
            Debug.Log("Processing Volume Enabled");
            postProcessingVolume.enabled = true;
            if (vignette != null)
            {
                vignette.active = true;
                vignette.intensity.Override(0.45f);
                Debug.Log(" Vignette Enabled");
            }
            else
            {
                vignette.active = true;
                vignette.intensity.Override(0.45f);
                Debug.LogWarning(" Vignette not found in volume.");
            }
        }
        else
        {
            Debug.LogWarning("Post Processing Volume not assigned.");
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

    //Disable the vignette when the object is disabled
    public void DisableVignette()
    {
        if (postProcessingVolume != null)
        {
            postProcessingVolume.enabled = false;

            if (vignette != null)
            {
                vignette.active = false;
            }
        }
    }

}