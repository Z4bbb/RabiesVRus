using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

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
        if (globalVolume != null && globalVolume.profile.TryGet(out vignette))
        {
            vignette.intensity.value = 0f;
            vignette.active = false; // start disabled
        }
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Update()
    {
        if (isPulsing && vignette != null)
        {
            float pulse = Mathf.Sin(Time.time * pulseSpeed);
            float normalized = (pulse + 1f) / 2f;

            vignette.intensity.value =
                Mathf.Lerp(minIntensity, maxIntensity, normalized);
            vignette.active = true;
        }
    }

    // Called when dog bites player
    public void OnDogBite()
    {
        isPulsing = true;
    }

    // Stop pulsing when scene loads
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopPulsing();
    }

    public void StopPulsing()
    {
        isPulsing = false;
        if (vignette != null)
        {
            vignette.intensity.value = 0f;
            vignette.active = false;
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        StopPulsing();
    }

    void OnDisable()
    {
        StopPulsing();
    }
}
