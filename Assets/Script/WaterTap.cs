using UnityEngine;
using UnityEngine.Events;

public class WaterTapVR : MonoBehaviour
{
    public Animator Tap;                  
    public ParticleSystem RunningWater;   
    public AudioSource openSound;         
    public GameObject handle;             
    public UnityEvent onOpen;
    public UnityEvent onClose;

    private bool isRunning = false;       
    private bool isTouched = false;
    private GameObject presser;           

    private Quaternion startRot;
    private Quaternion turnedRot;
    private float handleTurnAngle = -30f; // how far it turns when touched
    private float returnSpeed = 5f;       // how fast it goes back

    void Start()
    {
        if (handle != null)
        {
            startRot = handle.transform.localRotation;
            turnedRot = Quaternion.Euler(handle.transform.localEulerAngles + new Vector3(handleTurnAngle, 0f, 0f));
        }

        RunningWater.Stop();
        openSound.Stop();
    }

    void Update()
    {
        // smoothly return handle to start rotation when not touched
        if (!isTouched && handle != null)
        {
            handle.transform.localRotation = Quaternion.Lerp(
                handle.transform.localRotation,
                startRot,
                Time.deltaTime * returnSpeed
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name.Contains("Interaction") || other.name.Contains("Controller") || other.CompareTag("Hand"))
        {
            presser = other.gameObject;
            isTouched = true;

            if (handle != null)
                handle.transform.localRotation = turnedRot;

            ToggleWater();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == presser)
        {
            isTouched = false;
        }
    }

    private void ToggleWater()
    {
        isRunning = !isRunning;

        Tap.SetBool("Open", isRunning);
        Tap.SetBool("Closed", !isRunning);

        if (isRunning)
        {
            RunningWater.Play();
            openSound.Play();
            onOpen.Invoke();
        }
        else
        {
            RunningWater.Stop();
            openSound.Pause();
            onClose.Invoke();
        }
    }
}
