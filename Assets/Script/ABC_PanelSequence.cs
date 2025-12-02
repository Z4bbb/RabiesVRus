using UnityEngine;
using System.Collections;

public class AnimalBiteCenterSequence : MonoBehaviour
{
    [Header("Panels")]
    public GameObject welcomePanel;
    public GameObject[] patientPanels;
    public GameObject cleaningPanel1;
    public GameObject cleaningPanel2;
    public GameObject cleaningPanel3;
    public GameObject vaccinationPanel1;
    public GameObject vaccinationPanel2;

    [Header("Extras")]
    public GameObject timerCanvas;
    public GameObject rabies_vaccine;

    [Header("Doctor")]
    public Animator doctorAnimator;

    // guard so the sequence only runs once
    bool sequenceStarted = false;

    void Start()
    {
        // Make sure everything is off at start
        if (welcomePanel != null) welcomePanel.SetActive(false);
        if (patientPanels != null)
            foreach (var p in patientPanels) if (p != null) p.SetActive(false);
        if (cleaningPanel1 != null) cleaningPanel1.SetActive(false);
        if (cleaningPanel2 != null) cleaningPanel2.SetActive(false);
        if (cleaningPanel3 != null) cleaningPanel3.SetActive(false);
        if (vaccinationPanel1 != null) vaccinationPanel1.SetActive(false);
        if (vaccinationPanel2 != null) vaccinationPanel2.SetActive(false);
        if (timerCanvas != null) timerCanvas.SetActive(false);
        if (rabies_vaccine != null) rabies_vaccine.SetActive(false);
    }

    // Called externally by the trigger
    public void StartSequenceExternally()
    {
        if (sequenceStarted)
        {
            Debug.Log("AnimalBiteCenterSequence: sequence already started, ignoring StartSequenceExternally call.");
            return;
        }

        if (!gameObject.activeInHierarchy)
        {
            Debug.LogWarning("AnimalBiteCenterSequence: manager is not active.");
            return;
        }

        sequenceStarted = true;
        Debug.Log("AnimalBiteCenterSequence: Starting SequenceFlow coroutine.");
        StartCoroutine(SequenceFlow());
    }

    IEnumerator SequenceFlow()
    {
        Debug.Log("SequenceFlow: STEP 1 — Welcome Panel");
        if (doctorAnimator != null) doctorAnimator.Play("Talking 1", 0, 0f);
        yield return StartCoroutine(FadeIn(welcomePanel));
        yield return new WaitForSeconds(5f);
        yield return StartCoroutine(FadeOut(welcomePanel));

        Debug.Log("SequenceFlow: STEP 2 — Random Patient Panel");
        if (patientPanels == null || patientPanels.Length == 0)
        {
            Debug.LogError("SequenceFlow: patientPanels not assigned or empty!");
            yield break;
        }

        int index = Random.Range(0, patientPanels.Length);
        GameObject selectedPatientPanel = patientPanels[index];

        if (doctorAnimator != null) doctorAnimator.Play("Talking 2", 0, 0f);
        yield return StartCoroutine(FadeIn(selectedPatientPanel));
        // Now wait for player button to call OnPatientNextButton()
        Debug.Log("SequenceFlow: waiting for OnPatientNextButton()...");
    }

    public void OnPatientNextButton()
    {
        Debug.Log("OnPatientNextButton called.");
        StartCoroutine(PatientPanelNext());
    }

    IEnumerator PatientPanelNext()
    {
        GameObject activePatient = null;
        foreach (GameObject p in patientPanels) if (p != null && p.activeSelf) activePatient = p;

        if (activePatient == null)
        {
            Debug.LogError("PatientPanelNext: no active patient panel found!");
            yield break;
        }

        if (doctorAnimator != null) doctorAnimator.Play("Talking 1", 0, 0f);
        yield return StartCoroutine(FadeToNextPanel(activePatient, cleaningPanel1));
        Debug.Log("PatientPanelNext: arrived at cleaningPanel1 (waiting for cleaning buttons).");
    }

    // Button 1 on cleaningPanel1 -> cleaningPanel2
    public void OnCleaning1Button1()
    {
        StartCoroutine(CleaningBranch(cleaningPanel2));
    }

    // Button 2 on cleaningPanel1 -> cleaningPanel3
    public void OnCleaning1Button2()
    {
        StartCoroutine(CleaningBranch(cleaningPanel3));
    }

    IEnumerator CleaningBranch(GameObject nextPanel)
    {
        if (doctorAnimator != null) doctorAnimator.Play("Talking 2", 0, 0f);

        yield return StartCoroutine(FadeToNextPanel(cleaningPanel1, nextPanel));

        // Show next cleaning panel for 4 seconds
        yield return new WaitForSeconds(4f);
        yield return StartCoroutine(FadeOut(nextPanel));

        // Proceed to Vaccination Panel 1
        if (doctorAnimator != null) doctorAnimator.Play("Helping Out", 0, 0f);

        vaccinationPanel1.SetActive(true);
        StartCoroutine(FadeIn(vaccinationPanel1));

        if (timerCanvas != null) timerCanvas.SetActive(true);
        if (rabies_vaccine != null) rabies_vaccine.SetActive(true);

        yield return new WaitForSeconds(6f);

        // Hide timer and vaccine objects (no fade)
        if (timerCanvas != null) timerCanvas.SetActive(false);
        if (rabies_vaccine != null) rabies_vaccine.SetActive(false);

        // Vaccination Panel 2
        if (doctorAnimator != null) doctorAnimator.Play("Talking 2", 0, 0f);
        yield return StartCoroutine(FadeToNextPanel(vaccinationPanel1, vaccinationPanel2));

        Debug.Log("CleaningBranch: finished sequence.");
    }

    // Fade helpers unchanged
    IEnumerator FadeIn(GameObject panel)
    {
        if (panel == null) yield break;
        panel.SetActive(true);
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null) cg = panel.AddComponent<CanvasGroup>();
        cg.alpha = 0f;

        float t = 0f;
        float dur = 0.5f;
        while (t < dur)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(0f, 1f, t / dur);
            yield return null;
        }
        cg.alpha = 1f;
    }

    IEnumerator FadeOut(GameObject panel)
    {
        if (panel == null) yield break;
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null) cg = panel.AddComponent<CanvasGroup>();
        cg.alpha = 1f;

        float t = 0f;
        float dur = 0.5f;
        while (t < dur)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(1f, 0f, t / dur);
            yield return null;
        }
        panel.SetActive(false);
    }

    IEnumerator FadeToNextPanel(GameObject current, GameObject next)
    {
        if (current != null) yield return StartCoroutine(FadeOut(current));
        if (next != null) yield return StartCoroutine(FadeIn(next));
    }
}
