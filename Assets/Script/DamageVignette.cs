using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DamageVignette : MonoBehaviour
{
    public Volume globalVolume;

    private Vignette vignette;

    private bool isPulsing = false;
    public float pulseSpeed = 2f;
    public float minIntensity = 0.25f;
    public float maxIntensity = 0.45f;

    void Start()
    {
        if (globalVolume.profile.TryGet(out vignette))
        {
            vignette.intensity.value = 0f;
        }
    }

    void Update()
    {
        if (isPulsing && vignette != null)
        {
            // Pulse using sine wave
            float pulse = Mathf.Sin(Time.time * pulseSpeed);
            float normalized = (pulse + 1f) / 2f;

            vignette.intensity.value =
                Mathf.Lerp(minIntensity, maxIntensity, normalized);
        }
    }

    // Called when dog bites player
    public void OnDogBite()
    {
        isPulsing = true;
    }
}
