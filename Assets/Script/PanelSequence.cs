using UnityEngine;
using System.Collections;

public class PanelSequenceScene2Fade : MonoBehaviour
{
    [Header("Panels")]
    public GameObject[] panels; // 9 panels
    public float fadeDuration = 0.5f;

    [Header("Player & Triggers")]
    public Transform player;
    public Transform ringTarget;
    public float triggerDistance = 1.5f;

    [Header("Gameplay Flags")]
    public bool soapPickedUp = false;

    [Header("UI Elements")]
    public GameObject timerCanvas; // Assign your Timer Canvas in the inspector


    void Start()
    {
        StartCoroutine(ShowPanels());
    }

    IEnumerator ShowPanels()
    {
        // Hide all panels at start
        foreach (GameObject p in panels)
        {
            CanvasGroup cg = p.GetComponent<CanvasGroup>();
            if (cg == null) cg = p.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            p.SetActive(false);
        }

        // Panel 1
        yield return StartCoroutine(FadeInPanel(panels[0]));
        yield return new WaitForSeconds(5f);

        // Panel 2
        yield return StartCoroutine(FadeToNextPanel(panels[0], panels[1]));

        // Panel 3
        yield return new WaitForSeconds(5f);
        yield return StartCoroutine(FadeToNextPanel(panels[1], panels[2]));

        // -----------------------
        // Show Timer 3 sec after Panel 3
        // -----------------------
        yield return new WaitForSeconds(3f);
        if (timerCanvas != null)
        {
            StartCoroutine(FadeInTimer());
        }

        // Panel 4
        yield return new WaitForSeconds(7f);
        yield return StartCoroutine(FadeToNextPanel(panels[2], panels[3]));


        // Panel 5
        // Fade out timer before showing Panel 5
        if (timerCanvas != null && timerCanvas.activeSelf)
        {
            yield return StartCoroutine(FadeOutTimer());
        }
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(FadeToNextPanel(panels[3], panels[4]));

        // Panel 6 (the one with 2 buttons)
        yield return new WaitForSeconds(3f);
        yield return StartCoroutine(FadeToNextPanel(panels[4], panels[5]));

        // STOP — Buttons will trigger Panels 7, 8, 9
    }

    // Fade helpers
    IEnumerator FadeInPanel(GameObject panel)
    {
        panel.SetActive(true);
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }
        cg.alpha = 1f;
    }

    IEnumerator FadeOutPanel(GameObject panel)
    {
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            yield return null;
        }

        cg.alpha = 0f;
        panel.SetActive(false);
    }

    IEnumerator FadeToNextPanel(GameObject previous, GameObject next)
    {
        yield return StartCoroutine(FadeOutPanel(previous));
        yield return StartCoroutine(FadeInPanel(next));
    }

    // -----------------------
    // Timer Fade In
    // -----------------------
    IEnumerator FadeInTimer()
    {
        timerCanvas.SetActive(true);
        CanvasGroup cg = timerCanvas.GetComponent<CanvasGroup>();
        if (cg == null) cg = timerCanvas.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        float timer = 0f;
        float fadeTime = 0.5f;
        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(0f, 1f, timer / fadeTime);
            yield return null;
        }
        cg.alpha = 1f;
    }

    IEnumerator FadeOutTimer()
    {
        if (timerCanvas == null) yield break;

        CanvasGroup cg = timerCanvas.GetComponent<CanvasGroup>();
        if (cg == null) cg = timerCanvas.AddComponent<CanvasGroup>();

        // Wait 7 seconds before starting to fade out
        yield return new WaitForSeconds(7f);

        float timer = 0f;
        float fadeTime = 0.5f;

        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(1f, 0f, timer / fadeTime);
            yield return null;
        }

        cg.alpha = 0f;
        timerCanvas.SetActive(false);
    }


    // -----------------------------
    // BUTTON ACTIONS
    // -----------------------------

    // 🔵 BUTTON 1 → Panel 7 → Panel 8 → Panel 9
    public void OnPanel6Button1()
    {
        Debug.Log("Button 1 clicked → show Panel 7 → 8 → 9");
        StartCoroutine(Button1Sequence());
    }

    IEnumerator Button1Sequence()
    {
        // Panel 6 → Panel 7
        yield return StartCoroutine(FadeToNextPanel(panels[5], panels[6]));

        // After 4 sec → Panel 9
        yield return new WaitForSeconds(4f);
        yield return StartCoroutine(FadeToNextPanel(panels[6], panels[8]));

        // After 4 sec → Panel 9
        // yield return new WaitForSeconds(4f);
        // yield return StartCoroutine(FadeToNextPanel(panels[7], panels[8]));
    }

    // 🔴 BUTTON 2 → Panel 8 → Panel 9
    public void OnPanel6Button2()
    {
        Debug.Log("Button 2 clicked → show Panel 8 → 9");
        StartCoroutine(Button2Sequence());
    }

    IEnumerator Button2Sequence()
    {
        // Panel 6 → Panel 8
        yield return StartCoroutine(FadeToNextPanel(panels[5], panels[7]));

        // After 4 sec → Panel 9
        yield return new WaitForSeconds(4f);
        yield return StartCoroutine(FadeToNextPanel(panels[7], panels[8]));
    }
}
