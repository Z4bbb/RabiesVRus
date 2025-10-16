using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayController : MonoBehaviour
{
    public Slider yearSlider;
    public float playSpeed = 1.5f; // seconds per year

    private bool isPlaying = false;
    private Coroutine playRoutine;

    public void TogglePlay()
    {
        if (isPlaying)
        {
            // Only stop if coroutine actually exists
            if (playRoutine != null)
            {
                StopCoroutine(playRoutine);
                playRoutine = null;
            }
            isPlaying = false;
            Debug.Log("Playback stopped");
        }
        else
        {
            playRoutine = StartCoroutine(PlayTimeline());
            isPlaying = true;
            Debug.Log("Playback started");
        }
    }

    IEnumerator PlayTimeline()
    {
        while (isPlaying)
        {
            yearSlider.value += 1;

            if (yearSlider.value > yearSlider.maxValue)
                yearSlider.value = yearSlider.minValue;

            yield return new WaitForSeconds(playSpeed);
        }
    }
}