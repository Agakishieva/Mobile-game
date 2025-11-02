using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Prolog : MonoBehaviour
{

    [Header("timings")]
    [SerializeField] private float camflyTimer = 5f;
    [SerializeField] private float LetterRflash = 0.12f;
    [SerializeField] private float cam_zoom = 2;
    [SerializeField] private float gameSettings = 3.8f;
    [Header("imports")]

    [SerializeField] AudioProlog AudioProlog;

    // Animators
    [SerializeField] Animator cameraAnimator;
    [SerializeField] Animator furraAnimator;
    [SerializeField] Animator signAnimator;

    // Objects
    [SerializeField] GameObject sparks;

    // UI
    [SerializeField] private GameObject skipText;

    private void Start()
    {
        Statistic.Init();

        skipText.SetActive(false);
    }

    public void RunScenario()
    {
        StartCoroutine(Scene());
        if (GameSettings.GetStoredBool(GameSettings.prologShown))
        {
            StartCoroutine(ShowSkip());
        }
    }

    IEnumerator Scene()
    {
        cameraAnimator.SetBool("cam_fly 0", true);
        yield return new WaitForSeconds(camflyTimer);
        furraAnimator.SetBool("furra_move 0", true);
        AudioProlog.PlayPass();
        yield return new WaitForSeconds(LetterRflash);
        signAnimator.SetBool("LetterRflash", true);
        yield return new WaitForSeconds(cam_zoom);
        cameraAnimator.SetBool("cam_zoom 0", true);
        yield return new WaitForSeconds(0.4f);
        if (sparks)
        {
            sparks.SetActive(true);
            AudioProlog.PlaySign();
        }
        yield return new WaitForSeconds(0.6f);
        AudioProlog.PlayStop();
        yield return new WaitForSeconds(gameSettings);
        GameSettings.StoreBool(GameSettings.prologShown, true);

        Navigation.NavigateMain();
    }

    IEnumerator ShowSkip()
    {
        yield return new WaitForSeconds(1);
        Text text = skipText.GetComponent<Text>();
        Color color = new Color(text.color.r, text.color.g, text.color.b, 0);
        text.color = color;
        skipText.SetActive(true);

        for (float i = 0; i < 0.7f; i+= 0.01f)
        {
            color = new Color(text.color.r, text.color.g, text.color.b, i);
            text.color = color;
            yield return new WaitForSeconds(0.05f);
        }
    }
}
