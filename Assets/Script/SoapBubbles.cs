using UnityEngine;

public class SoapBubbles : MonoBehaviour
{
    public ParticleSystem bubbleParticles;
    public float dryDelay = 3f;   // seconds before soap dries
    private bool isWet = false;

    private float dryTimer = 0f;

    private void Start()
    {
        Debug.Log("Start....");
        if (bubbleParticles != null)
            bubbleParticles.Stop();
    }

    private void Update()
    {
        // Only count if the soap is wet
        if (isWet)
        {
            dryTimer -= Time.deltaTime;

            // If timer hits 0 → dry the soap
            if (dryTimer <= 0f)
            {
                Dry();
            }
        }
    }

    private void OnParticleCollision(GameObject other)
    {
        Debug.Log("Collided with....");
        if (other.CompareTag("Water"))
        {
            BecomeWet();
        }
        else
        {
            Debug.Log("Collided with non-water particle: " + other.name);
        }
    }

    void BecomeWet()
    {
        Debug.Log("Wet....");

        // Reset dry timer every time it gets wet
        dryTimer = dryDelay;

        // If already wet, don't restart particle
        if (isWet) return;

        isWet = true;
        bubbleParticles.Play();
        Debug.Log("Soap is now wet! Bubble effect on.");
    }

    void Dry()
    {
        if (!isWet) return;

        isWet = false;

        if (bubbleParticles != null)
            bubbleParticles.Stop();

        Debug.Log("Soap dried! Bubble effect off.");
    }
}
