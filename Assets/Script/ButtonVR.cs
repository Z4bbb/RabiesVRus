using UnityEngine;
using UnityEngine.Events;

public class ButtonVR : MonoBehaviour
{
    public GameObject button;          // the pressable part
    public UnityEvent onPress;
    public UnityEvent onRelease;

    private GameObject presser;
    private AudioSource sound;
    private bool isPressed;
    private Vector3 startPos;
    private Vector3 pressedPos;
    private float returnSpeed = 5f;    // how fast it goes back up

    void Start()
    {
        sound = button.GetComponent<AudioSource>();
        startPos = button.transform.localPosition;
        pressedPos = startPos + new Vector3(0, -0.01f, 0); // moves 1cm down
        isPressed = false;
    }

    private void Update()
    {
        // Smoothly return to start position if not pressed
        if (!isPressed)
        {
            button.transform.localPosition = Vector3.Lerp(
                button.transform.localPosition,
                startPos,
                Time.deltaTime * returnSpeed
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isPressed && (other.name.Contains("Interaction") || other.name.Contains("Controller") || other.CompareTag("Hand")))
        {
            presser = other.gameObject;
            button.transform.localPosition = pressedPos;
            isPressed = true;
            onPress.Invoke();
            if (sound != null) sound.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == presser)
        {
            isPressed = false;
            onRelease.Invoke();
        }
    }

    public void SpawnSphere()
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        sphere.transform.localPosition = new Vector3(0, 1, 2);
        sphere.AddComponent<Rigidbody>();
    }
}